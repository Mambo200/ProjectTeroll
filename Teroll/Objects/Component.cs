using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects
{
    public abstract class Component
    {
        public GameObject Owner;

        public virtual void Update(GameTime gameTime, Level level) { }

        /// <summary>Optionale Darstellung (z. B. zum Sichtbarmachen von Trigger-Bereichen).</summary>
        public virtual void Draw(SpriteBatch spriteBatch) { }

        /// <summary>Merkt sich den Ausgangszustand. Wird einmalig aufgerufen, bevor das Objekt zum ersten Mal läuft.</summary>
        public virtual void CaptureStart() { }

        /// <summary>Setzt die Komponente in den Ausgangszustand zurück (wird vom Reset des Besitzers aufgerufen).</summary>
        public virtual void Reset() { }
    }

}