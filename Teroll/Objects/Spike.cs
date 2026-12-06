using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects
{
    public enum SpikeDirection
    {
        Up,     // Spitze zeigt nach oben (steht auf dem Boden)
        Down,   // Spitze zeigt nach unten (hängt an der Decke)
        Left,   // Spitze zeigt nach links
        Right   // Spitze zeigt nach rechts
    }

    /// <summary>
    /// Ein Spike mit dreieckiger Hurtbox. Position ist die obere linke Ecke des umschließenden Rechtecks.
    /// </summary>
    public class Spike : Hazard
    {
        public SpikeDirection Direction { get; }

        /// <summary>Länge der Grundseite in Pixeln.</summary>
        public int BaseLength { get; }

        /// <summary>Abstand von der Grundseite bis zur Spitze in Pixeln.</summary>
        public int Length { get; }

        public Color Color = Color.Red;

        private bool IsVertical => Direction == SpikeDirection.Up || Direction == SpikeDirection.Down;

        /// <summary>Umschließendes Rechteck des Spikes (Weltkoordinaten).</summary>
        public Rectangle Bounds =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                IsVertical ? BaseLength : Length,
                IsVertical ? Length : BaseLength);

        public override Rectangle Hurtbox => Bounds;

        public Spike(Vector2 position, SpikeDirection direction = SpikeDirection.Up, int baseLength = 16, int length = 16)
        {
            Position = position;
            Direction = direction;
            BaseLength = baseLength;
            Length = length;

            // Spikes sind nicht fest und Schüsse fliegen durch sie hindurch.
            CollisionSides = CollisionSide.None;
            CollidesWithProjectiles = false;
        }

        /// <summary>Erzeugt mehrere gleiche Spikes direkt nebeneinander (bzw. untereinander bei Left/Right).</summary>
        public static List<Spike> CreateRow(Vector2 start, int count, SpikeDirection direction = SpikeDirection.Up,
                                            int baseLength = 16, int length = 16)
        {
            var list = new List<Spike>();
            bool horizontal = direction == SpikeDirection.Up || direction == SpikeDirection.Down;

            for (int i = 0; i < count; i++)
            {
                Vector2 pos = horizontal
                    ? new Vector2(start.X + i * baseLength, start.Y)
                    : new Vector2(start.X, start.Y + i * baseLength);

                list.Add(new Spike(pos, direction, baseLength, length));
            }

            return list;
        }

        /// <summary>Die drei Eckpunkte des Dreiecks in Weltkoordinaten.</summary>
        public Vector2[] GetTriangle()
        {
            Rectangle b = Bounds;
            float x = b.X, y = b.Y, w = b.Width, h = b.Height;

            switch (Direction)
            {
                case SpikeDirection.Up:
                    return new[] { new Vector2(x, y + h), new Vector2(x + w, y + h), new Vector2(x + w / 2f, y) };
                case SpikeDirection.Down:
                    return new[] { new Vector2(x, y), new Vector2(x + w, y), new Vector2(x + w / 2f, y + h) };
                case SpikeDirection.Left:
                    return new[] { new Vector2(x + w, y), new Vector2(x + w, y + h), new Vector2(x, y + h / 2f) };
                default: // Right
                    return new[] { new Vector2(x, y), new Vector2(x, y + h), new Vector2(x + w, y + h / 2f) };
            }
        }

        public override bool Hits(Rectangle playerHurtbox)
        {
            if (!Bounds.Intersects(playerHurtbox))
                return false;

            return Helper.Geometry.PolygonIntersectsRectangle(GetTriangle(), playerHurtbox);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // Platzhalter-Grafik: Dreieck aus 1-Pixel-Linien. Wird später durch eine Textur ersetzt.
            Rectangle b = Bounds;
            Texture2D pixel = Helper.TextureLibrary.Pixel;

            if (IsVertical)
            {
                for (int i = 0; i < b.Height; i++)
                {
                    // Up: Spitze oben (Zeile 0 ist schmal). Down: Spitze unten.
                    int step = Direction == SpikeDirection.Up ? i + 1 : b.Height - i;
                    int w = Math.Max(1, (int)Math.Round(b.Width * step / (double)b.Height));
                    int x = b.X + (b.Width - w) / 2;

                    spriteBatch.Draw(pixel, new Rectangle(x, b.Y + i, w, 1), Color);
                }
            }
            else
            {
                for (int i = 0; i < b.Width; i++)
                {
                    // Left: Spitze links. Right: Spitze rechts.
                    int step = Direction == SpikeDirection.Left ? i + 1 : b.Width - i;
                    int h = Math.Max(1, (int)Math.Round(b.Height * step / (double)b.Width));
                    int y = b.Y + (b.Height - h) / 2;

                    spriteBatch.Draw(pixel, new Rectangle(b.X + i, y, 1, h), Color);
                }
            }
        }
    }
}