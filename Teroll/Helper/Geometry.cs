using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Teroll.Helper
{
    public static class Geometry
    {
        /// <summary>
        /// Prüft, ob ein konvexes Polygon (z. B. ein Dreieck) ein Rechteck überlappt (Separating Axis Theorem).
        /// Bloßes Berühren der Kanten zählt nicht als Überlappung.
        /// </summary>
        public static bool PolygonIntersectsRectangle(Vector2[] polygon, Rectangle rect)
        {
            Vector2[] rectPoints =
            {
                new Vector2(rect.Left, rect.Top),
                new Vector2(rect.Right, rect.Top),
                new Vector2(rect.Right, rect.Bottom),
                new Vector2(rect.Left, rect.Bottom)
            };

            // Achsen des Rechtecks
            if (!OverlapOnAxis(polygon, rectPoints, Vector2.UnitX)) return false;
            if (!OverlapOnAxis(polygon, rectPoints, Vector2.UnitY)) return false;

            // Achsen des Polygons (Normalen der Kanten)
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 edge = polygon[(i + 1) % polygon.Length] - polygon[i];
                Vector2 axis = new Vector2(-edge.Y, edge.X);

                if (!OverlapOnAxis(polygon, rectPoints, axis))
                    return false;
            }

            return true;
        }

        private static bool OverlapOnAxis(Vector2[] a, Vector2[] b, Vector2 axis)
        {
            Project(a, axis, out float minA, out float maxA);
            Project(b, axis, out float minB, out float maxB);

            return maxA > minB && maxB > minA;
        }

        private static void Project(Vector2[] points, Vector2 axis, out float min, out float max)
        {
            min = float.MaxValue;
            max = float.MinValue;

            foreach (var p in points)
            {
                float v = Vector2.Dot(p, axis);
                if (v < min) min = v;
                if (v > max) max = v;
            }
        }
    }
}