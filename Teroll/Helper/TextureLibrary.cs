using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Teroll.Helper
{
    public static class TextureLibrary
    {
        public static Texture2D Platform { get; set; }

        public static Texture2D Spike { get; set; }

        /// <summary>1x1 weiße Textur zum Zeichnen von Linien und gefüllten Flächen.</summary>
        public static Texture2D Pixel { get; private set; }

        static TextureLibrary()
        {
            Platform = Game1.Get.Content.Load<Texture2D>("Tiles\\slice03_03");
            Spike = Game1.Get.Content.Load<Texture2D>("Spikes\\spike-16x15");

            Pixel = new Texture2D(Game1.Get.GraphicsDevice, 1, 1);
            Pixel.SetData(new[] { Color.White });
        }
    }
}