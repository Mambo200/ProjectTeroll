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

        /// <summary>Länge der Grundseite in Pixeln bei Scale 1.</summary>
        public int BaseLength { get; }

        /// <summary>Abstand von der Grundseite bis zur Spitze in Pixeln bei Scale 1.</summary>
        public int Length { get; }

        /// <summary>
        /// Skalierung des Spikes (1 = Originalgröße, 0.5 = halb so groß). X streckt in der Welt waagerecht,
        /// Y senkrecht, unabhängig von der Richtung des Spikes. Sprite und Hurtbox ändern sich gemeinsam.
        /// Die obere linke Ecke (Position) bleibt dabei stehen. Lässt sich auch zur Laufzeit ändern.
        /// </summary>
        public Vector2 Scale { get; set; } = Vector2.One;

        /// <summary>Rechnet eine Pixelgröße mit der Skalierung um (gerundet, mindestens 1 Pixel).</summary>
        public static int Scaled(int value, float scale)
        {
            return Math.Max(1, (int)Math.Round(value * scale, MidpointRounding.AwayFromZero));
        }

        /// <summary>Breite des umschließenden Rechtecks (waagerecht, mit Scale.X).</summary>
        private int ScaledWidth => Scaled(IsVertical ? BaseLength : Length, Scale.X);

        /// <summary>Höhe des umschließenden Rechtecks (senkrecht, mit Scale.Y).</summary>
        private int ScaledHeight => Scaled(IsVertical ? Length : BaseLength, Scale.Y);

        public Color Color = Color.Red;

        private bool IsVertical => Direction == SpikeDirection.Up || Direction == SpikeDirection.Down;

        /// <summary>
        /// Das Rechteck, das den Spike genau umschließt (Weltkoordinaten, mit Skalierung). Die obere linke Ecke ist
        /// Position. Bei Up und Down ist die Breite die Grundseite, bei Left und Right sind Breite und Höhe vertauscht.
        /// Aus diesem Rechteck entstehen das Dreieck der Hurtbox und die Zeichnung des Sprites.
        /// </summary>
        public Rectangle Bounds =>
            new Rectangle(
                (int)Position.X,
                (int)Position.Y,
                ScaledWidth,
                ScaledHeight);

        public override Rectangle Hurtbox => Bounds;

        public Spike(Vector2 position, SpikeDirection direction = SpikeDirection.Up, int baseLength = 16, int length = 15,
                     Vector2? scale = null)
        {
            Position = position;
            Direction = direction;
            BaseLength = baseLength;
            Length = length;
            Scale = scale ?? Vector2.One;
            
            // Spikes sind nicht fest und Schüsse fliegen durch sie hindurch.
            CollisionSides = CollisionSide.None;
            CollidesWithProjectiles = false;
        }

        /// <summary>Erzeugt mehrere gleiche Spikes direkt nebeneinander (bzw. untereinander bei Left/Right).</summary>
        public static List<Spike> CreateRow(Vector2 start, int count, SpikeDirection direction = SpikeDirection.Up,
                                            int baseLength = 16, int length = 15, Vector2? scale = null)
        {
            var list = new List<Spike>();
            bool horizontal = direction == SpikeDirection.Up || direction == SpikeDirection.Down;

            Vector2 sc = scale ?? Vector2.One;

            // Abstand = skalierte Grundseite, damit die Spikes weiterhin lückenlos nebeneinander stehen
            // (waagerecht mit Scale.X, bei Left/Right untereinander mit Scale.Y)
            int spacing = Scaled(baseLength, horizontal ? sc.X : sc.Y);

            for (int i = 0; i < count; i++)
            {
                Vector2 pos = horizontal
                    ? new Vector2(start.X + i * spacing, start.Y)
                    : new Vector2(start.X, start.Y + i * spacing);

                list.Add(new Spike(pos, direction, baseLength, length, sc));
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
            Texture2D? sprite = Helper.TextureLibrary.Spike;

            if (sprite != null)
                DrawSprite(spriteBatch, sprite);
            else
                DrawPlaceholder(spriteBatch);
        }

        /// <summary>
        /// Zeichnet das Sprite (Spitze oben) passend zur Richtung. Das Sprite wird auf die Maße
        /// BaseLength x Length gebracht. Bei 16x15 passiert das ohne Skalierung.
        /// </summary>
        private void DrawSprite(SpriteBatch spriteBatch, Texture2D sprite)
        {
            Rectangle b = Bounds;

            switch (Direction)
            {
                case SpikeDirection.Up:
                    spriteBatch.Draw(sprite, b, null, Color.White, 0f, Vector2.Zero, SpriteEffects.None, 0.1f);
                    break;

                case SpikeDirection.Down:
                    spriteBatch.Draw(sprite, b, null, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);
                    break;

                case SpikeDirection.Right:
                    // 90 Grad im Uhrzeigersinn: Die Spitze zeigt nach rechts.
                    spriteBatch.Draw(
                        sprite,
                        new Vector2(b.X + b.Width, b.Y),
                        null,
                        Color.White,
                        MathHelper.PiOver2,
                        Vector2.Zero,
                        new Vector2(b.Height / (float)sprite.Width, b.Width / (float)sprite.Height),
                        SpriteEffects.None,
                        0f);
                    break;

                default: // Left
                    // 90 Grad gegen den Uhrzeigersinn: Die Spitze zeigt nach links.
                    spriteBatch.Draw(
                        sprite,
                        new Vector2(b.X, b.Y + b.Height),
                        null,
                        Color.White,
                        -MathHelper.PiOver2,
                        Vector2.Zero,
                        new Vector2(b.Height / (float)sprite.Width, b.Width / (float)sprite.Height),
                        SpriteEffects.None,
                        0f);
                    break;
            }
        }

        // Platzhalter-Grafik, falls kein Sprite im Content-Projekt liegt: Dreieck aus 1-Pixel-Linien.
        private void DrawPlaceholder(SpriteBatch spriteBatch)
        {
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