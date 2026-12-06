using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Teroll.Objects
{
    /// <summary>
    /// Basisklasse für alles, was den Spieler bei Berührung tötet (Spikes, Gegner, Fallen ...).
    /// Ein Hazard ist nicht automatisch fest: Ob der Spieler dagegen laufen kann, bestimmen
    /// Collider und CollisionSides wie bei jedem GameObject.
    /// </summary>
    public abstract class Hazard : GameObject
    {
        /// <summary>Einfache rechteckige Hurtbox (Weltkoordinaten). Für andere Formen Hits überschreiben.</summary>
        public virtual Rectangle Hurtbox => Rectangle.Empty;

        /// <summary>Trifft dieser Hazard die übergebene Spieler-Hurtbox?</summary>
        public virtual bool Hits(Rectangle playerHurtbox)
        {
            return Hurtbox.Intersects(playerHurtbox);
        }
    }
}