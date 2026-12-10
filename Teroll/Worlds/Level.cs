using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Entitys;
using Teroll.Objects;
using Teroll.Tiles;

namespace Teroll.Worlds
{
    public class Level
    {
        // Größe des sichtbaren Bereichs (Fenster). Entspricht der Mindestgröße eines Screens.
        public const int ViewportWidthPx = Tilemap.MinWidthTiles * Tile.Size;
        public const int ViewportHeightPx = Tilemap.MinHeightTiles * Tile.Size;

        public readonly List<Screen> Screens = new List<Screen>();
        public Screen ActiveScreen { get; private set; }

        public List<Entity> GlobalEntities = new List<Entity>();

        private Vector2 _cameraPosition = Vector2.Zero;
        public Vector2 CameraPosition => _cameraPosition;

        // Wo der Spieler nach dem Tod geladen wird (später: letzter Checkpoint)
        public Screen SpawnScreen { get; private set; }
        public Vector2 SpawnPosition { get; private set; }

        /// <summary>Der zuletzt berührte echte Checkpoint (null, solange noch keiner erreicht wurde).</summary>
        public Checkpoint? CurrentCheckpoint { get; private set; }

        /// <summary>Wird ausgelöst, wenn ein Checkpoint berührt wurde. Später der Ort für das Speichern.</summary>
        public event Action<Checkpoint>? CheckpointReached;

        /// <summary>Aktuelle Schwierigkeitsstufe. Objekte, die darin nicht vorkommen, sind inaktiv.</summary>
        public Difficulty CurrentDifficulty { get; set; } = Difficulty.Normal;

        private bool _started = false;

        /// <summary>
        /// Fügt einen Screen an der Position (tileX, tileY) hinzu. Die Position ist in Tiles angegeben,
        /// gemessen von der oberen linken Ecke der Welt. Der erste hinzugefügte Screen ist der aktive.
        /// </summary>
        public Screen AddScreen(Tilemap map, int tileX, int tileY)
        {
            var screen = new Screen(map, new Vector2(tileX * Tile.Size, tileY * Tile.Size));

            foreach (var other in Screens)
            {
                if (other.WorldBounds.Intersects(screen.WorldBounds))
                    throw new InvalidOperationException(
                        $"Screen '{map.DEBUGNAME}' überlappt sich mit Screen '{other.Tilemap.DEBUGNAME}'.");
            }

            Screens.Add(screen);

            if (ActiveScreen == null)
            {
                ActiveScreen = screen;
                _cameraPosition = screen.WorldPosition;
            }

            return screen;
        }

        /// <summary>Legt fest, wo der Spieler nach dem Tod geladen wird (Weltkoordinaten, obere linke Ecke).</summary>
        public void SetSpawn(Screen screen, Vector2 worldPosition)
        {
            SpawnScreen = screen;
            SpawnPosition = worldPosition;
        }

        /// <summary>Wird von einem Checkpoint aufgerufen, wenn der Spieler ihn berührt.</summary>
        public void ReachCheckpoint(Checkpoint checkpoint, Player player)
        {
            // Screen, in dem der Checkpoint liegt
            Screen screen = ActiveScreen;
            Point center = checkpoint.Area.Center;

            foreach (var s in Screens)
            {
                if (s.WorldBounds.Contains(center))
                {
                    screen = s;
                    break;
                }
            }

            SetSpawn(screen, checkpoint.GetRespawnPosition(player));
            CurrentCheckpoint = checkpoint;

            CheckpointReached?.Invoke(checkpoint);
        }

        // ---------------------------------------------------------
        //  AKTIVE OBJEKTE (siehe ActivationMode)
        // ---------------------------------------------------------

        /// <summary>
        /// Alle Objekte, die gerade laufen: Objekte des aktiven Screens, bereits aktivierte
        /// ActivateOnScreenEnter-Objekte und AlwaysActive-Objekte aus allen Screens.
        /// </summary>
        public IEnumerable<GameObject> RunningObjects()
        {
            foreach (var screen in Screens)
            {
                bool screenActive = screen == ActiveScreen;

                foreach (var obj in screen.Objects)
                {
                    if (obj.IsDestroyed || obj.MarkedForRemoval)
                        continue;

                    // Existiert das Objekt in der aktuellen Schwierigkeitsstufe?
                    if ((obj.Difficulties & CurrentDifficulty) == 0)
                        continue;

                    bool running;
                    switch (obj.Activation)
                    {
                        case ActivationMode.AlwaysActive:
                            running = true;
                            break;
                        case ActivationMode.ActivateOnScreenEnter:
                            running = screenActive || obj.Triggered;
                            break;
                        default:
                            running = screenActive;
                            break;
                    }

                    if (running)
                        yield return obj;
                }
            }
        }

        /// <summary>Wird aufgerufen, wenn ein Screen aktiv wird.</summary>
        private void EnterScreen(Screen screen)
        {
            foreach (var obj in screen.Objects)
            {
                if (obj.Activation == ActivationMode.WhileScreenActive)
                {
                    // Raum wird bei jedem Betreten frisch aufgebaut
                    obj.Reset();
                }
                else if (obj.Activation == ActivationMode.ActivateOnScreenEnter && !obj.Triggered)
                {
                    obj.Reset();
                    obj.Triggered = true;
                }
            }
        }

        /// <summary>Setzt alle Objekte in allen Screens in den Ausgangszustand zurück.</summary>
        private void ResetAllObjects()
        {
            foreach (var screen in Screens)
            {
                // Schüsse und andere endgültig entfernte Objekte löschen
                screen.Objects.RemoveAll(o => o is Projectile || o.MarkedForRemoval);

                foreach (var obj in screen.Objects)
                    obj.Reset();
            }
        }

        // ---------------------------------------------------------
        //  RESPAWN
        // ---------------------------------------------------------
        public void Respawn(Player player)
        {
            ResetAllObjects();

            ActiveScreen = SpawnScreen ?? ActiveScreen;
            player.Respawn(SpawnPosition);

            EnterScreen(ActiveScreen);
            UpdateCamera(player);
        }

        // ---------------------------------------------------------
        //  UPDATE / DRAW
        // ---------------------------------------------------------
        private void Start()
        {
            _started = true;

            foreach (var screen in Screens)
                foreach (var obj in screen.Objects)
                    obj.CaptureStart();

            if (SpawnScreen == null)
                SetSpawn(ActiveScreen, Game1.Get.Player.Position);

            EnterScreen(ActiveScreen);
        }

        public void Update(GameTime gameTime)
        {
            if (!_started)
                Start();

            foreach (var e in GlobalEntities)
                e.Update(gameTime, this);

            // Kopie der Liste, damit Objekte beim Update andere Objekte hinzufügen oder entfernen dürfen
            var running = new List<GameObject>(RunningObjects());

            foreach (var obj in running)
            {
                obj.CaptureStart();
                obj.Update(gameTime, this);
                obj.UpdateComponents(gameTime, this);
            }

            // Objekte entfernen, die sich selbst dafür markiert haben (z. B. verbrauchte Schüsse)
            foreach (var screen in Screens)
                screen.Objects.RemoveAll(o => o.MarkedForRemoval);

            Player player = Game1.Get.Player;

            if (!player.IsDead)
                CheckHazards(player, running);

            TryScreenTransition(player);
            UpdateCamera(player);
        }

        private void CheckHazards(Player player, List<GameObject> running)
        {
            Rectangle hurtbox = player.Hurtbox;

            foreach (var obj in running)
            {
                if (obj is Hazard hazard && !hazard.IsDestroyed && !hazard.MarkedForRemoval
                    && hazard.Hits(hurtbox))
                {
                    player.Die();
                    return;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D tileTexture)
        {
            // Reihenfolge: Objekte hinter den Tiles, dann die Tiles, dann alles andere (spätere Aufrufe
            // liegen im SpriteBatch oben). Die Objektliste wird einmal geholt, damit beide Durchläufe
            // dieselben Objekte sehen.
            var running = new List<GameObject>(RunningObjects());

            foreach (var obj in running)
            {
                if (obj.Layer != DrawLayer.BehindTiles) continue;
                obj.Draw(spriteBatch);
                obj.DrawComponents(spriteBatch);
            }

            // Nur der aktive Screen wird als Tilemap gezeichnet. Die Kamera bleibt in seinem Bereich,
            // dadurch ist nie ein Teil eines Nachbar-Screens zu sehen.
            ActiveScreen.Tilemap.Draw(spriteBatch, ActiveScreen.WorldPosition, tileTexture);

            foreach (var e in ActiveScreen.LocalEntities)
                e.Draw(spriteBatch);

            foreach (var e in GlobalEntities)
                e.Draw(spriteBatch);

            foreach (var obj in running)
            {
                if (obj.Layer != DrawLayer.InFrontOfTiles) continue;
                obj.Draw(spriteBatch);
                obj.DrawComponents(spriteBatch);
            }
        }

        // ---------------------------------------------------------
        //  KAMERA: folgt dem Spieler, bleibt aber im aktiven Screen
        // ---------------------------------------------------------
        private void UpdateCamera(Player player)
        {
            Rectangle bounds = ActiveScreen.WorldBounds;
            Point center = player.Collider.Center;

            // Screens sind nie kleiner als der Viewport, daher ist min <= max.
            float x = MathHelper.Clamp(
                center.X - ViewportWidthPx / 2f,
                bounds.Left,
                bounds.Right - ViewportWidthPx);

            float y = MathHelper.Clamp(
                center.Y - ViewportHeightPx / 2f,
                bounds.Top,
                bounds.Bottom - ViewportHeightPx);

            // Auf ganze Pixel runden, sonst flimmert die Pixelgrafik.
            _cameraPosition = new Vector2(
                (float)Math.Round(x),
                (float)Math.Round(y));
        }

        // ---------------------------------------------------------
        //  SCREEN-WECHSEL (Weltkoordinaten, keine Neupositionierung nötig)
        // ---------------------------------------------------------
        public void TryScreenTransition(Player player)
        {
            if (player.IsDead)
                return;

            // --- Horizontal ---
            Rectangle bounds = ActiveScreen.WorldBounds;
            Point center = player.Collider.Center;
            int probeY = Math.Clamp(center.Y, bounds.Top, bounds.Bottom - 1);

            // Kein Screen auf der anderen Seite: Der Spieler ist aus der Welt gefallen (Sicherheitsnetz)
            if (center.X >= bounds.Right)
            {
                if (!SwitchToScreenAt(new Point(bounds.Right, probeY)))
                    player.Die();
            }
            else if (center.X < bounds.Left)
            {
                if (!SwitchToScreenAt(new Point(bounds.Left - 1, probeY)))
                    player.Die();
            }

            if (player.IsDead)
                return;

            // --- Vertikal (Bereich und Mitte neu bestimmen, falls gewechselt wurde) ---
            bounds = ActiveScreen.WorldBounds;
            center = player.Collider.Center;
            int probeX = Math.Clamp(center.X, bounds.Left, bounds.Right - 1);

            if (center.Y >= bounds.Bottom)
            {
                if (!SwitchToScreenAt(new Point(probeX, bounds.Bottom)))
                    player.Die();
            }
            else if (center.Y < bounds.Top)
            {
                // Oben ohne Screen: Der Sprung endet an der Kante, kein Tod
                if (!SwitchToScreenAt(new Point(probeX, bounds.Top - 1)))
                    player.Position.Y = bounds.Top;
            }
        }

        /// <summary>Macht den Screen aktiv, der den Punkt enthält. Gibt false zurück, wenn dort keiner liegt.</summary>
        private bool SwitchToScreenAt(Point worldPoint)
        {
            foreach (var screen in Screens)
            {
                if (screen != ActiveScreen && screen.WorldBounds.Contains(worldPoint))
                {
                    // Schüsse verschwinden beim Screen-Wechsel
                    ActiveScreen.Objects.RemoveAll(o => o is Projectile || o.MarkedForRemoval);

                    ActiveScreen = screen;
                    EnterScreen(screen);
                    return true;
                }
            }

            return false;
        }
    }
}