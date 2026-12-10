using System;
using System.Collections.Generic;
using System.Text;

namespace Teroll
{
    /// <summary>Schwierigkeitsstufen als Flags. Ein Objekt kann in mehreren Stufen vorkommen.</summary>
    [Flags]
    public enum Difficulty
    {
        None = 0,

        Easy = 1,
        Normal = 2,
        Tas = 4,

        All = Easy | Normal | Tas
    }
}