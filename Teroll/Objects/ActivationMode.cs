using System;
using System.Collections.Generic;
using System.Text;

namespace Teroll.Objects
{
    /// <summary>Legt fest, wann ein GameObject aktiv ist (Update, Zeichnen, Kollision, Gefahr).</summary>
    public enum ActivationMode
    {
        /// <summary>
        /// Standard. Das Objekt ist nur aktiv, solange sein Screen der aktive Screen ist.
        /// Bei jedem Betreten des Screens wird es in den Ausgangszustand zurückgesetzt.
        /// </summary>
        WhileScreenActive,

        /// <summary>
        /// Das Objekt wird aktiv, sobald der Spieler seinen Screen betritt, und bleibt danach aktiv,
        /// auch wenn der Spieler den Screen wieder verlässt (z. B. ein Gegner, der den Spieler verfolgt).
        /// Erst ein Respawn (Tod) setzt es zurück.
        /// </summary>
        ActivateOnScreenEnter,

        /// <summary>Das Objekt ist von Spielbeginn an immer aktiv, unabhängig vom Screen.</summary>
        AlwaysActive
    }
}