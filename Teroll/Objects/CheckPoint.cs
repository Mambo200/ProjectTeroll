using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects
{
    /// <summary>
    /// Ein echter Checkpoint. Wird er berührt, lädt der Respawn den Spieler ab sofort hier.
    /// Der Zustand "aktuell" liegt im Level (Level.CurrentCheckpoint), nicht im Objekt.
    /// </summary>
    public class Checkpoint : Trigger
    {
        public const int Size = 32;

        /// <summary>Verschiebung der Respawn-Position relativ zur Mitte des Checkpoints (in Pixeln).</summary>
        public Vector2 RespawnOffset;

        private readonly CheckpointLook _look = new CheckpointLook();

        /// <summary>Wie lange der Checkpoint nach einer Berührung anders aussieht (Sekunden).</summary>
        public float HighlightDuration
        {
            get => _look.HighlightDuration;
            set => _look.HighlightDuration = value;
        }

        /// <param name="position">Obere linke Ecke (32x32 Pixel).</param>
        /// <param name="difficulties">In welchen Schwierigkeitsstufen der Checkpoint existiert.</param>
        /// <param name="respawnOffset">Verschiebung der Respawn-Position von der Mitte aus.</param>
        public Checkpoint(Vector2 position, Difficulty difficulties = Difficulty.All, Vector2 respawnOffset = default)
            : base(position, Size, Size)
        {
            Difficulties = difficulties;
            RespawnOffset = respawnOffset;
        }

        /// <summary>Position (obere linke Ecke des Spielers), an der der Spieler geladen wird: mittig im Checkpoint plus Offset.</summary>
        public Vector2 GetRespawnPosition(Player player)
        {
            Rectangle area = Area;
            Rectangle c = player.Collider;

            return new Vector2(
                area.Center.X - c.Width / 2f,
                area.Center.Y - c.Height / 2f) + RespawnOffset;
        }

        protected override void OnPlayerEnter(Player player, Level level)
        {
            level.ReachCheckpoint(this, player);
            _look.Highlight();

            base.OnPlayerEnter(player, level);
        }

        public override void Reset()
        {
            base.Reset();
            _look.Reset();
        }

        public override void Update(GameTime gameTime, Level level)
        {
            base.Update(gameTime, level);
            _look.Update(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            _look.Draw(spriteBatch, Area);
            base.Draw(spriteBatch);
        }
    }
}