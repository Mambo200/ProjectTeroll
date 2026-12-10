using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Teroll.Objects
{
    /// <summary>
    /// Gemeinsames Aussehen von Checkpoint und FakeCheckpoint. Beide Klassen haben sonst nichts miteinander zu tun.
    /// Nach einer Berührung sieht das Objekt kurz anders aus (Highlight) und wechselt dann zurück.
    /// Hier später die Sprites austauschen.
    /// </summary>
    public class CheckpointLook
    {
        /// <summary>Wie lange das Highlight nach einer Berührung sichtbar ist (Sekunden).</summary>
        public float HighlightDuration = 3f;

        private float _timer = 0f;

        public bool IsHighlighted => _timer > 0f;

        public void Highlight() => _timer = HighlightDuration;

        public void Reset() => _timer = 0f;

        public void Update(GameTime gameTime)
        {
            if (_timer > 0f)
                _timer = Math.Max(0f, _timer - (float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle area)
        {
            Texture2D pixel = Helper.TextureLibrary.Pixel;

            // Platzhalter: Fahnenstange mit Fahne
            spriteBatch.Draw(pixel, new Rectangle(area.X + 6, area.Y + 2, 4, area.Height - 2), Color.White);
            spriteBatch.Draw(
                pixel,
                new Rectangle(area.X + 10, area.Y + 2, 16, 12),
                IsHighlighted ? Color.LimeGreen : Color.Orange);
        }
    }
}