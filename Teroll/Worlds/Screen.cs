using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Entitys;
using Teroll.Objects;
using Teroll.Tiles;

namespace Teroll.Worlds
{
    public class Screen
    {
        public Tilemap Tilemap;
        public List<Entity> LocalEntities = new List<Entity>();
        public List<GameObject> Objects = new();

        /// <summary>Obere linke Ecke des Screens in Weltkoordinaten (Pixel).</summary>
        public Vector2 WorldPosition { get; }

        /// <summary>Bereich des Screens in Weltkoordinaten (Pixel). Die Kamera verlässt diesen Bereich nie.</summary>
        public Rectangle WorldBounds =>
            new Rectangle(
                (int)WorldPosition.X,
                (int)WorldPosition.Y,
                Tilemap.WidthPx,
                Tilemap.HeightPx);

        public Screen(Tilemap map, Vector2 worldPosition)
        {
            if (map.Width < Tilemap.MinWidthTiles || map.Height < Tilemap.MinHeightTiles)
                throw new ArgumentException(
                    $"Ein Screen muss mindestens {Tilemap.MinWidthTiles}x{Tilemap.MinHeightTiles} Tiles groß sein " +
                    $"(übergeben: {map.Width}x{map.Height}, Screen '{map.DEBUGNAME}').");

            Tilemap = map;
            WorldPosition = worldPosition;
        }
    }
}