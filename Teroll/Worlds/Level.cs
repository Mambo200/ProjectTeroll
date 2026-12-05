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

        public void Update(GameTime gameTime)
        {
            foreach (var e in GlobalEntities)
                e.Update(gameTime, this);

            foreach (var obj in ActiveScreen.Objects)
                obj.Update(gameTime, this);

            // Objekte entfernen, die sich selbst dafür markiert haben (z. B. verbrauchte Schüsse)
            ActiveScreen.Objects.RemoveAll(o => o.MarkedForRemoval);

            TryScreenTransition(Game1.Get.Player);
            UpdateCamera(Game1.Get.Player);
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D tileTexture)
        {
            // Nur der aktive Screen wird gezeichnet. Die Kamera bleibt in seinem Bereich,
            // dadurch ist nie ein Teil eines Nachbar-Screens zu sehen.
            ActiveScreen.Tilemap.Draw(spriteBatch, ActiveScreen.WorldPosition, tileTexture);

            foreach (var e in ActiveScreen.LocalEntities)
                e.Draw(spriteBatch);

            foreach (var e in GlobalEntities)
                e.Draw(spriteBatch);

            foreach (var obj in ActiveScreen.Objects)
                obj.Draw(spriteBatch);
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
            // --- Horizontal ---
            Rectangle bounds = ActiveScreen.WorldBounds;
            Point center = player.Collider.Center;
            int probeY = Math.Clamp(center.Y, bounds.Top, bounds.Bottom - 1);

            if (center.X >= bounds.Right)
            {
                // Rechts raus
                if (!SwitchToScreenAt(new Point(bounds.Right, probeY)))
                    player.Position.X = bounds.Right - player.Collider.Width;
            }
            else if (center.X < bounds.Left)
            {
                // Links raus
                if (!SwitchToScreenAt(new Point(bounds.Left - 1, probeY)))
                    player.Position.X = bounds.Left;
            }

            // --- Vertikal (Bereich und Mitte neu bestimmen, falls oben gewechselt wurde) ---
            bounds = ActiveScreen.WorldBounds;
            center = player.Collider.Center;
            int probeX = Math.Clamp(center.X, bounds.Left, bounds.Right - 1);

            if (center.Y >= bounds.Bottom)
            {
                // Unten raus
                if (!SwitchToScreenAt(new Point(probeX, bounds.Bottom)))
                    player.Position.Y = bounds.Bottom - player.Collider.Height;
            }
            else if (center.Y < bounds.Top)
            {
                // Oben raus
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
                    return true;
                }
            }

            return false;
        }
    }
}