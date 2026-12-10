namespace Teroll.Objects
{
    /// <summary>In welcher Ebene ein GameObject gezeichnet wird (relativ zu den Tiles).</summary>
    public enum DrawLayer
    {
        /// <summary>Hinter den Tiles: Tiles verdecken das Objekt (z. B. Spikes, die aus der Wand herausfahren).</summary>
        BehindTiles,

        /// <summary>Vor den Tiles (Standard): Das Objekt wird über den Tiles gezeichnet.</summary>
        InFrontOfTiles
    }
}