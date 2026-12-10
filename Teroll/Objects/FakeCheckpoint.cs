using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects
{
    /// <summary>
    /// Ein falscher Save-Point. Sieht aus wie ein Checkpoint (auch das kurze Highlight nach der Berührung),
    /// setzt aber keinen Respawn-Punkt. Stattdessen läuft der übergebene Effekt, z. B. um den Spieler zu töten.
    /// Er hat mit der Klasse Checkpoint nichts zu tun, nur das Aussehen (CheckpointLook) ist gemeinsam.
    /// </summary>
    public class FakeCheckpoint : Trigger
    {
        private readonly CheckpointLook _look = new CheckpointLook();

        /// <param name="effect">Was passiert bei Berührung, z. B. (player, level) => player.Die().</param>
        public FakeCheckpoint(Vector2 position, Action<Player, Level>? effect = null, Difficulty difficulties = Difficulty.All)
            : base(position, Checkpoint.Size, Checkpoint.Size)
        {
            Entered = effect;
            Difficulties = difficulties;
        }

        protected override void OnPlayerEnter(Player player, Level level)
        {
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