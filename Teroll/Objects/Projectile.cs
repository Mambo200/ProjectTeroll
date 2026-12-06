using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Tiles;
using Teroll.Worlds;

namespace Teroll.Objects
{
    /// <summary>
    /// Ein Schuss. Fliegt geradeaus ohne Gravitation und verschwindet bei einer Wand,
    /// einem Objekt mit CollidesWithProjectiles, beim Verlassen des Screens oder nach Ablauf der Lebensdauer.
    /// </summary>
    public class Projectile : GameObject
    {
        public const int Width = 8;
        public const int Height = 4;

        public float Speed = 500f;       // Pixel pro Sekunde
        public float Lifetime = 5f;      // Sekunden

        private readonly Vector2 _velocity;
        private float _age = 0f;

        public override Rectangle Collider =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                Width,
                Height);

        /// <param name="position">Obere linke Ecke des Projektils (Weltkoordinaten).</param>
        /// <param name="direction">1 = nach rechts, -1 = nach links.</param>
        public Projectile(Vector2 position, int direction)
        {
            Position = position;
            _velocity = new Vector2(Math.Sign(direction) * Speed, 0f);

            // Das Projektil selbst blockiert weder den Spieler noch andere Schüsse.
            CollisionSides = CollisionSide.None;
            CollidesWithProjectiles = false;
        }

        public override void Update(GameTime gameTime, Level level)
        {
            if (MarkedForRemoval)
                return;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Lebensdauer
            _age += dt;
            if (_age >= Lifetime)
            {
                MarkedForRemoval = true;
                return;
            }

            Position += _velocity * dt;

            Screen screen = level.ActiveScreen;
            Rectangle rect = Collider;

            // Screen verlassen
            if (!screen.WorldBounds.Intersects(rect))
            {
                MarkedForRemoval = true;
                return;
            }

            // Wand (Tilemap, lokale Koordinaten)
            Rectangle local = new Rectangle(
                rect.X - (int)screen.WorldPosition.X,
                rect.Y - (int)screen.WorldPosition.Y,
                rect.Width,
                rect.Height);

            foreach (var tile in screen.Tilemap.GetNearbyTiles(local))
            {
                if (tile.IsSolid && local.Intersects(tile.Collider))
                {
                    MarkedForRemoval = true;
                    return;
                }
            }

            // Objekte (Blöcke, Plattformen, später Gegner)
            foreach (var obj in level.RunningObjects())
            {
                if (obj == this || obj.MarkedForRemoval || !obj.CollidesWithProjectiles)
                    continue;

                if (rect.Intersects(obj.Collider))
                {
                    obj.OnHitByProjectile(this);
                    MarkedForRemoval = true;
                    return;
                }
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Platzhalter: vorhandene Textur, gelb eingefärbt. Wird später durch eine eigene Grafik ersetzt.
            spriteBatch.Draw(
                Helper.TextureLibrary.Platform,
                Collider,
                Color.Yellow);
        }
    }
}