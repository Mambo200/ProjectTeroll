using Microsoft.Xna.Framework;
using System;

namespace Teroll.Helper
{
    /// <summary>
    /// Spielzeit. Läuft, solange Update aufgerufen wird (auch während der Spieler tot ist).
    /// Für die Pause wird Update später einfach nicht aufgerufen.
    /// </summary>
    public class GameTimer
    {
        public TimeSpan Elapsed { get; private set; } = TimeSpan.Zero;

        public void Update(GameTime gameTime)
        {
            Elapsed += gameTime.ElapsedGameTime;
        }

        public void Reset()
        {
            Elapsed = TimeSpan.Zero;
        }

        /// <summary>mm:ss.cc, ab einer Stunde h:mm:ss.cc.</summary>
        public static string Format(TimeSpan time)
        {
            if (time < TimeSpan.Zero)
                time = TimeSpan.Zero;

            int hours = (int)time.TotalHours;
            int centis = time.Milliseconds / 10;

            if (hours >= 1)
                return $"{hours}:{time.Minutes:D2}:{time.Seconds:D2}.{centis:D2}";

            return $"{time.Minutes:D2}:{time.Seconds:D2}.{centis:D2}";
        }
    }
}