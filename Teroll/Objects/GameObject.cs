using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects
{
    public abstract class GameObject
    {
        public Vector2 Position;
        public bool IsActive = true;

        public virtual Rectangle Collider =>
            Rectangle.Empty;

        public CollisionSide CollisionSides { get; set; }
            = CollisionSide.All;

        /// <summary>
        /// Gibt an, ob Schüsse (Projektile) mit diesem Objekt kollidieren und dabei verschwinden.
        /// true: Der Schuss trifft das Objekt (Wand, Block, Gegner). false: Der Schuss fliegt hindurch.
        /// </summary>
        public bool CollidesWithProjectiles { get; set; } = true;

        /// <summary>Markiert das Objekt zum Entfernen. Das Level entfernt es nach dem Update-Durchlauf.</summary>
        public bool MarkedForRemoval = false;

        /// <summary>
        /// Wird aufgerufen, wenn ein Projektil dieses Objekt trifft (nur wenn CollidesWithProjectiles true ist).
        /// Gegner können hier später z. B. Schaden nehmen. Hier keine Objekte direkt aus Screen.Objects
        /// entfernen, stattdessen MarkedForRemoval setzen.
        /// </summary>
        public virtual void OnHitByProjectile(Projectile projectile) { }

        public virtual void Update(GameTime gameTime, Level level) { }
        public virtual void Draw(SpriteBatch spriteBatch) { }
    }
}