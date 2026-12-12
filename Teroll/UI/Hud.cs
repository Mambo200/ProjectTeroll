using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Teroll.Helper;
using Teroll.Worlds;

namespace Teroll.Ui
{
    /// <summary>
    /// Anzeige von Timer und Todeszähler oben rechts in Bildschirmkoordinaten (ohne Kamera).
    /// Sichtbar, solange der Spieler tot ist (Game Over). Im Spiel nur, wenn ShowTimerWhilePlaying gesetzt ist.
    /// </summary>
    public class Hud
    {
        private const string Skull = "\u2620";

        private readonly SpriteFont _font;

        /// <summary>
        /// Zeigt Timer und Todeszähler auch während des Spielens. Standard: aus.
        /// Wird später von den Einstellungen des Spielstands gesetzt (im TAS-Modus immer an).
        /// </summary>
        public bool ShowTimerWhilePlaying { get; set; } = false;

        public float Scale { get; set; } = 1f;
        public int Margin { get; set; } = 10;

        public Hud(SpriteFont font)
        {
            _font = font;
        }

        public bool IsVisible(bool playerDead) => playerDead || ShowTimerWhilePlaying;

        public void Draw(SpriteBatch spriteBatch, TimeSpan time, int deaths, bool playerDead)
        {
            if (!IsVisible(playerDead))
                return;

            string timeText = GameTimer.Format(time);
            string deathText = deaths + " " + Skull;

            spriteBatch.Begin();

            float y = Margin;
            DrawRight(spriteBatch, timeText, y);
            y += _font.LineSpacing * Scale;
            DrawRight(spriteBatch, deathText, y);

            spriteBatch.End();
        }

        // Rechtsbündig, mit dunklem Schatten für die Lesbarkeit.
        private void DrawRight(SpriteBatch spriteBatch, string text, float y)
        {
            Vector2 size = _font.MeasureString(text) * Scale;
            Vector2 pos = new Vector2(Level.ViewportWidthPx - Margin - size.X, y);

            spriteBatch.DrawString(_font, text, pos + new Vector2(1, 1), Color.Black, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, text, pos, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
        }
    }
}