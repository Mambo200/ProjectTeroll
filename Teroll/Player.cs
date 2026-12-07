using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting;
using Teroll.Entitys;
using Teroll.Objects;
using Teroll.Tiles;
using Teroll.Worlds;

namespace Teroll
{
    public class Player : Entity
    {
        public Rectangle Collider =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                16,
                32
            );

        /// <summary>Hurtbox des Spielers (14x30): 1 Pixel pro Seite kleiner als der Collider.</summary>
        public Rectangle Hurtbox
        {
            get
            {
                Rectangle c = Collider;
                return new Rectangle(c.X + 1, c.Y + 1, c.Width - 2, c.Height - 2);
            }
        }

        private Texture2D _texture;
        private Vector2 _velocity;

        // Tod und Neustart
        public Keys ReloadKey = Keys.R;         // lädt den letzten Checkpoint (lebendig oder tot)
        private bool _reloadPressedLastFrame = false;
        public bool IsDead { get; private set; }
        public int Deaths { get; private set; } // Todeszähler (später Teil des Spielstands)

        private bool _jumpPressedLastFrame = false;

        // Schießen
        public Keys ShootKey = Keys.C;
        public int maxProjectiles = 5;          // maximal gleichzeitig aktive Schüsse
        public float shootInterval = 0.25f;     // Mindestzeit zwischen zwei Schüssen (Sekunden)
        private float _shootCooldown = 0f;
        private bool _shootPressedLastFrame = false;
        private readonly List<Projectile> _shots = new List<Projectile>();
        private int _facing = 1;                // 1 = schaut nach rechts, -1 = nach links

        private Vector2 _previousPosition;

        private float _moveSpeed = 200f;
        private float _slowSpeed = 100f;
        private float _gravity = 900f;
        private float _maxYVelocity = 500f;
        private float _jumpStrength = -350f;
        public int snapDistance = 3;

        private bool _isOnPlatform = false;
        private bool _isOnGround = false;
        private int _jumpsLeft = 2;
        public int maxJumpsAvailable = 5;

        public Player(Texture2D texture, Vector2 startPos)
        {
            _texture = texture;
            Position = startPos;
        }

        // ---------------------------------------------------------
        //  UPDATE (Level → Player)
        // ---------------------------------------------------------
        public override void Update(GameTime gameTime, Level level)
        {
            // R lädt den letzten Checkpoint neu, egal ob der Spieler lebt oder tot ist.
            bool reloadPressed = Keyboard.GetState().IsKeyDown(ReloadKey);
            bool reload = reloadPressed && !_reloadPressedLastFrame;
            _reloadPressedLastFrame = reloadPressed;

            if (reload)
            {
                // Ein Tod wurde schon beim Sterben gezählt, ein freiwilliger Neustart zählt jetzt.
                if (!IsDead)
                    Deaths++;

                level.Respawn(this);
                return;
            }

            // Tot: keine Eingabe, keine Bewegung. Es geht nur mit R weiter.
            if (IsDead)
                return;

            _previousPosition = Position;

            Tilemap map = level.ActiveScreen.Tilemap;

            Vector2 screenOffset = level.ActiveScreen.WorldPosition;

            UpdateInternal(gameTime, map, screenOffset, level);
        }

        // ---------------------------------------------------------
        //  INTERNES UPDATE (Tilemap + Offset)
        // ---------------------------------------------------------
        private void UpdateInternal(GameTime gameTime, Tilemap map, Vector2 screenOffset, Level level)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var k = Keyboard.GetState();

            // ---------------------------------------------------------
            // Movement Input
            // ---------------------------------------------------------
            float speed = k.IsKeyDown(Keys.LeftShift) ? _slowSpeed : _moveSpeed;

            if (k.IsKeyDown(Keys.Left))
            {
                _velocity.X = -speed;
                _facing = -1;
            }
            else if (k.IsKeyDown(Keys.Right))
            {
                _velocity.X = speed;
                _facing = 1;
            }
            else
                _velocity.X = 0;

            // ---------------------------------------------------------
            // Jump Input
            // ---------------------------------------------------------
            bool jumpPressed = k.IsKeyDown(Keys.Space);

            if (jumpPressed && !_jumpPressedLastFrame)
            {
                if (_isOnGround)
                {
                    _velocity.Y = _jumpStrength;
                    _isOnGround = false;
                    _jumpsLeft = maxJumpsAvailable - 1;
                }
                else if (_jumpsLeft > 0)
                {
                    _velocity.Y = _jumpStrength;
                    _jumpsLeft--;
                }
            }

            if (!jumpPressed && _velocity.Y < 0)
                _velocity.Y += 20f;

            _jumpPressedLastFrame = jumpPressed;

            // ---------------------------------------------------------
            // Shoot Input (ein Schuss pro Tastendruck)
            // ---------------------------------------------------------
            _shootCooldown = Math.Max(0f, _shootCooldown - dt);

            bool shootPressed = k.IsKeyDown(ShootKey);
            if (shootPressed && !_shootPressedLastFrame)
                TryShoot(level);
            _shootPressedLastFrame = shootPressed;

            // ---------------------------------------------------------
            // 1) Horizontal Movement
            // ---------------------------------------------------------
            Position.X += _velocity.X * dt;

            var tileX = GetCollidingTileLocal(map, screenOffset);
            if (tileX != null)
            {
                if (_velocity.X > 0)
                    Position.X = tileX.Collider.Left + screenOffset.X - Collider.Width;
                else if (_velocity.X < 0)
                    Position.X = tileX.Collider.Right + screenOffset.X;

                _velocity.X = 0;
            }

            // Horizontal: GameObjects (nur Achse X, nur nach der X-Bewegung)
            ResolveObjectsHorizontal(Game1.Get.testLevel);

            // ---------------------------------------------------------
            // 2) Vertical Movement
            // ---------------------------------------------------------
            Position.Y += _velocity.Y * dt;

            _isOnGround = false;        // WICHTIG: Reset hier
            _isOnPlatform = false;      // WICHTIG: Reset hier

            var tileY = GetCollidingTileLocal(map, screenOffset);
            if (tileY != null)
            {
                if (_velocity.Y > 0)
                {
                    Position.Y = tileY.Collider.Top + screenOffset.Y - Collider.Height;
                    HitGround();
                }
                else if (_velocity.Y < 0)
                {
                    Position.Y = tileY.Collider.Bottom + screenOffset.Y;
                }

                _velocity.Y = 0;
            }
            else
            {
                // SnapDistance für Tiles
                Rectangle probe = Collider;
                probe.Y += snapDistance;

                var snapTile = GetCollidingTileLocal(map, screenOffset, probe);

                if (snapTile != null && _velocity.Y >= 0)
                {
                    Position.Y = snapTile.Collider.Top + screenOffset.Y - Collider.Height;
                    HitGround();
                }
            }

            // ---------------------------------------------------------
            // 3) Vertical: GameObjects (nur Achse Y, nur nach der Y-Bewegung)
            // ---------------------------------------------------------
            ResolveObjectsVertical(Game1.Get.testLevel);

            // ---------------------------------------------------------
            // 4) Gravity
            // ---------------------------------------------------------
            if (!_isOnGround && !_isOnPlatform)
            {
                _velocity.Y += _gravity * dt;
                _velocity.Y = Math.Min(_velocity.Y, _maxYVelocity);
            }
            else
            {
                _velocity.Y = 0;
            }

            Derbug.SetText(_jumpsLeft.ToString());
        }

        // ---------------------------------------------------------
        //  TILE COLLISION (lokale Koordinaten!)
        // ---------------------------------------------------------
        private Tile GetCollidingTileLocal(Tilemap map, Vector2 offset, Rectangle? customRect = null)
        {
            Rectangle worldRect = customRect ?? Collider;

            // Welt → lokale Screen-Koordinaten
            Rectangle localRect = new Rectangle(
                (int)(worldRect.X - offset.X),
                (int)(worldRect.Y - offset.Y),
                worldRect.Width,
                worldRect.Height
            );

            foreach (var tile in map.GetNearbyTiles(localRect))
            {
                if (tile.IsSolid && localRect.Intersects(tile.Collider))
                    return tile;
            }

            return null;
        }

        // ---------------------------------------------------------
        //  OBJEKT-KOLLISION, pro Achse getrennt
        // ---------------------------------------------------------
        private void ResolveObjectsHorizontal(Level level)
        {
            if (_velocity.X == 0)
                return;

            foreach (var obj in level.RunningObjects())
            {
                if (!Collider.Intersects(obj.Collider))
                    continue;

                if (_velocity.X > 0 && CanHitLeft(obj))
                {
                    Position.X = obj.Collider.Left - Collider.Width;
                    _velocity.X = 0;
                }
                else if (_velocity.X < 0 && CanHitRight(obj))
                {
                    Position.X = obj.Collider.Right;
                    _velocity.X = 0;
                }
            }
        }

        private void ResolveObjectsVertical(Level level)
        {
            bool collided = false;

            foreach (var obj in level.RunningObjects())
            {
                if (!Collider.Intersects(obj.Collider))
                    continue;

                if (_velocity.Y > 0 && CanHitTop(obj))
                {
                    Position.Y = obj.Collider.Top - Collider.Height;
                    HitGround();
                    collided = true;
                }
                else if (_velocity.Y < 0 && CanHitBottom(obj))
                {
                    Position.Y = obj.Collider.Bottom;
                    _velocity.Y = 0;
                    collided = true;
                }
            }

            if (collided || _velocity.Y < 0)
                return;

            // SnapDistance: kleine Lücke nach unten überbrücken (Blöcke + Plattformen)
            Rectangle probe = Collider;
            probe.Y += snapDistance;

            foreach (var obj in level.RunningObjects())
            {
                if (!probe.Intersects(obj.Collider) || !CanHitTop(obj))
                    continue;

                Position.Y = obj.Collider.Top - Collider.Height;
                HitGround();

                if (obj is MovingPlatform mp)
                {
                    _isOnPlatform = true;
                    Position.X += mp.Position.X - mp.PreviousPosition.X;
                }
                break;
            }
        }

        private GameObject GetCollidingObject(Level level)
        {
            foreach (var obj in level.RunningObjects())
            {
                if (Collider.Intersects(obj.Collider))
                    return obj;
            }

            return null;
        }
        private GameObject GetCollidingObject(Level level, Rectangle rect)
        {
            foreach (var obj in level.RunningObjects())
            {
                if (rect.Intersects(obj.Collider))
                    return obj;
            }

            return null;
        }

        // ---------------------------------------------------------
        //  SCHIESSEN
        // ---------------------------------------------------------
        private void TryShoot(Level level)
        {
            if (_shootCooldown > 0f)
                return;

            // Verbrauchte oder beim Screen-Wechsel entfernte Schüsse aus der Zählung nehmen
            _shots.RemoveAll(s => s.MarkedForRemoval);

            if (_shots.Count >= maxProjectiles)
                return;

            Rectangle c = Collider;
            float x = _facing > 0 ? c.Right : c.Left - Projectile.Width;
            float y = c.Center.Y - Projectile.Height / 2f;

            var shot = new Projectile(new Vector2(x, y), _facing);
            level.ActiveScreen.Objects.Add(shot);
            _shots.Add(shot);

            _shootCooldown = shootInterval;
        }

        // ---------------------------------------------------------
        //  TOD UND RESPAWN
        // ---------------------------------------------------------
        public void Die()
        {
            if (IsDead)
                return;

            IsDead = true;
            Deaths++;
            _velocity = Vector2.Zero;
        }

        /// <summary>Wird vom Level aufgerufen, nachdem der Raum zurückgesetzt wurde.</summary>
        public void Respawn(Vector2 position)
        {
            Position = position;
            _previousPosition = position;
            _velocity = Vector2.Zero;

            IsDead = false;
            _isOnGround = false;
            _isOnPlatform = false;
            _jumpsLeft = 0;
            _facing = 1;
            _shootCooldown = 0f;
            _shots.Clear();

            // Gehaltene Tasten lösen nach dem Neustart keinen Sprung oder Schuss aus
            var k = Keyboard.GetState();
            _jumpPressedLastFrame = k.IsKeyDown(Keys.Space);
            _shootPressedLastFrame = k.IsKeyDown(ShootKey);
        }

        public void HitGround()
        {
            _isOnGround = true;
            _velocity.Y = 0;
            _jumpsLeft = maxJumpsAvailable;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead)
                return;

            spriteBatch.Draw(_texture, Position, null, Color.White, 0f, Vector2.Zero, new Vector2(.5f, 1),
                _facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }

        private bool CanLandOn(GameObject obj)
        {
            if (!obj.CollisionSides.HasFlag(CollisionSide.Top))
                return false;

            Rectangle previousCollider =
                new Rectangle(
                    (int)_previousPosition.X,
                    (int)_previousPosition.Y,
                    Collider.Width,
                    Collider.Height);

            return previousCollider.Bottom <= obj.Collider.Top
                   && _velocity.Y >= 0;
        }
    }
}