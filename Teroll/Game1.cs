using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using Teroll.Objects;
using Teroll.Tiles;
using Teroll.Ui;
using Teroll.Worlds;

namespace Teroll
{
    public class Game1 : Game
    {
        public static Game1 Get { get => _instance; }
        private static Game1 _instance;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Player Player { get; private set; }
        private Texture2D _playerTexture;

        private Texture2D _testTile;
        public Level testLevel;



#if DEBUG
        private SpriteFont _debugFont;
        private readonly Helper.GameTimer _gameTimer = new Helper.GameTimer();
        private Hud _hud;
#endif
        private Tilemap _map;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _instance = this;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            IsFixedTimeStep = true;
            Helper.Monitor.MonitorInfo? mInfo = Helper.Monitor.GetCurrentMonitorInfo(this.Window.Handle);
            if (mInfo != null)
            {
                TargetElapsedTime = TimeSpan.FromSeconds(1d / mInfo.Value.refreshRate);
            }

            // Celeste
            //_graphics.PreferredBackBufferWidth = 1280;
            //_graphics.PreferredBackBufferHeight = 736;

            // IWBTG
            _graphics.PreferredBackBufferWidth = Level.ViewportWidthPx;
            _graphics.PreferredBackBufferHeight = Level.ViewportHeightPx;
            //Window.AllowUserResizing = true;


            _graphics.SynchronizeWithVerticalRetrace = true;
            _graphics.ApplyChanges();            /* <-- 25 -->
             *\ /\
             *  ||
             *  19
             *  ||
             *\ \/                  */
            #region Level
            int[,] screen00 =
            {
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            };

            int[,] screen10 =
            {
                // oben leer
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1},
            };

            int[,] screen20 =
            {
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,1,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            };

            int[,] screen01 =
            {
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            };

            int[,] screen11 =
            {
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            };

            int[,] screen21 =
            {
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            };
            #endregion
            testLevel = new Level();

            // Position in Tiles (1 Screen = 25x19 Tiles). Der erste Screen ist der Start-Screen.

            // ***************
            // ***Erklärung***
            // ***************
            // Aufbau DEBUG:
            // [00][10][20]
            // [01][11][21]
            //
            // [00] ist nicht 25 tiles breit, sondern 35 tiles, daher muss [10] nicht um 25 verschoben sondern um 35 verschoben werden. Deswegen muss [20] auch nicht um 25 tiles*2 verschoben werden sondern 25 tiles*2+10.
            // [01] startet nicht bei 0, sondern bei 10. Würde [01] bei 0 starten so wäre ein Übergang von [01] nach [11] nicht möglich, da dort ein 10 tiles großes Loch wäre ohne Inhalt eines Screens.

            testLevel.AddScreen(new Tilemap(screen00) { DEBUGNAME = "00" }, 0, 0);
            testLevel.AddScreen(new Tilemap(screen10) { DEBUGNAME = "10" }, 35, 0);
            testLevel.AddScreen(new Tilemap(screen20) { DEBUGNAME = "20" }, 60, 0);

            testLevel.AddScreen(new Tilemap(screen01) { DEBUGNAME = "01" }, 10, 19);
            testLevel.AddScreen(new Tilemap(screen11) { DEBUGNAME = "11" }, 35, 19);
            testLevel.AddScreen(new Tilemap(screen21) { DEBUGNAME = "21" }, 60, 19);

            // Beispiel für einen größeren Screen (50x19) rechts neben screen20 (linke Seite offen, rechts eine Wand):
            // int[,] wide = new int[19, 50];
            // for (int x = 0; x < 50; x++) wide[18, x] = 1;   // Boden
            // for (int y = 0; y < 19; y++) wide[y, 49] = 1;   // rechte Wand
            // testLevel.AddScreen(new Tilemap(wide) { DEBUGNAME = "30" }, 75, 0);




            int[,] level =
                        {
                { 1, 1,1, 1,1, 1,1, 1,0, 1,1, 1,0, 0,0, 1,1, 1,1, 1,1, 1,1, 1,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 1,1, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 1,1, 1,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 1,1, 1,1, 1,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 1,1, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1, 0,0, 0,0, 0,0, 0,1 },
                { 1, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,0, 0,1 },
                { 1, 1,1, 1,1, 1,1, 1,0, 1,1, 1,0, 0,0, 1,1, 1,1, 1,1, 1,1, 1,1 },
                { 1, 1,1, 1,1, 1,1, 1,0, 1,1, 1,0, 0,0, 1,1, 1,1, 1,1, 1,1, 1,1 }
            };
            //_map = new Tilemap(level);


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            _playerTexture = Content.Load<Texture2D>("Player\\Player");
            Player = new Player(_playerTexture, new Vector2(100, 100));
            testLevel.SetSpawn(testLevel.ActiveScreen, Player.Position);

            _testTile = Content.Load<Texture2D>("Tiles\\slice03_03");

#if DEBUG
            _debugFont = Content.Load<SpriteFont>("Derbug\\DebugFont");
            _hud = new Hud(Content.Load<SpriteFont>("UI\\HudFont"));
            // _hud.ShowTimerWhilePlaying = true;   // Timer und Todeszähler auch während des Spielens anzeigen
            Derbug.Init(_spriteBatch, _debugFont);
#endif

            testLevel.ActiveScreen.Objects.Add(new MovingPlatform(new Vector2(200, 500)));
            var block = new TestBlock(new Vector2(400, 500));
            //block.CollisionSides = CollisionSide.Left | CollisionSide.Right | CollisionSide.Bottom | CollisionSide.Top;
            block.CollisionSides = CollisionSide.All;
            testLevel.ActiveScreen.Objects.Add(block);

            // Test: 4 Spikes nebeneinander auf dem Boden von Screen 00 (Boden-Oberkante bei y = 576).
            // spikeScale verkleinert oder vergrößert Sprite und Hurtbox (X = Breite, Y = Höhe).
            // Die Spikes stehen auf dem Boden, wenn y = Boden - skalierte Höhe ist.
            Vector2 spikeScale = new Vector2(0.5f, 0.5f);
            testLevel.ActiveScreen.Objects.AddRange(
                Spike.CreateRow(new Vector2(500, 576 - Spike.Scaled(15, spikeScale.Y)), 4, SpikeDirection.Up, 16, 15, spikeScale));

            // Test: ein echter Checkpoint (nicht in TAS) und ein falscher, der den Spieler tötet
            testLevel.ActiveScreen.Objects.Add(
                new Checkpoint(new Vector2(800, 544), Difficulty.Easy | Difficulty.Normal));
            testLevel.ActiveScreen.Objects.Add(
                new FakeCheckpoint(new Vector2(900, 544), (player, level) => player.Die()));
            //testLevel.ActiveScreen.Tilemap.Tiles[10,5] =  new SolidTile(300,300);

            // Beispiel: Trigger an einem Objekt (benötigt using Teroll.Objects.Collider;)
            // var platform = new MovingPlatform(new Vector2(200, 500));
            // platform.AddComponent(new TriggerComponent(32, 16)
            // {
            //     Offset = new Vector2(0, -16),   // direkt über der Plattform
            //     ShowArea = true,
            //     Entered = (player, level) => { /* Spieler steht auf der Plattform */ }
            // });
            // Mit FollowsOwner = false bleibt der Bereich an einer festen Stelle in der Welt.

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


#if DEBUG
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                maxFPS = double.MinValue;
                minFPS = double.MaxValue;
            }
#endif
            // TODO: Add your update logic here
            //Player.Update(gameTime, _map);
            _gameTimer.Update(gameTime);
            Player.Update(gameTime, testLevel);
            testLevel.Update(gameTime);


            base.Update(gameTime);
        }
#if DEBUG
        // MAX MIN FPS
        double maxFPS = double.MinValue;
        double minFPS = double.MaxValue;
#endif
        private void DrawCentered(string text, float y, float scale, Color color)
        {
            Vector2 size = _debugFont.MeasureString(text) * scale;
            Vector2 pos = new Vector2((Level.ViewportWidthPx - size.X) / 2f, y);

            _spriteBatch.DrawString(_debugFont, text, pos, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        // Game-Over-Anzeige in Bildschirmkoordinaten (ohne Kamera). Die Schrift enthält nur ASCII-Zeichen.
        private void DrawGameOver()
        {
            _spriteBatch.Begin();

            _spriteBatch.Draw(
                Helper.TextureLibrary.Pixel,
                new Rectangle(0, 0, Level.ViewportWidthPx, Level.ViewportHeightPx),
                Color.Black * 0.6f);

            DrawCentered("GAME OVER", 200, 4f, Color.Red);
            DrawCentered("Press R to restart", 290, 1.5f, Color.White);

            _spriteBatch.End();
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(
                transformMatrix: Matrix.CreateTranslation(-testLevel.CameraPosition.X, -testLevel.CameraPosition.Y, 0)
            );

            Player.Draw(_spriteBatch);

            // Tiles
            //_map.Draw(_spriteBatch, Vector2.Zero, _testTile);
            testLevel.Draw(_spriteBatch, _testTile);
#if DEBUG
            double currentFPS = 1 / gameTime.ElapsedGameTime.TotalSeconds;
            string toShow = string.Empty;
            Helper.Monitor.MonitorInfo? mInfo = Helper.Monitor.GetCurrentMonitorInfo(this.Window.Handle);
            toShow = mInfo == null ? string.Empty : Helper.Monitor.ConvertToString(mInfo.Value);
            if (currentFPS > maxFPS)
                maxFPS = currentFPS;
            if (currentFPS < minFPS)
                minFPS = currentFPS;
            //_spriteBatch.DrawString(
            //    _debugFont,
            //    currentFPS.ToString(),
            //    new Vector2(10, 10),
            //    Color.White);
            //Derbug.SetText(currentFPS.ToString());
            Derbug.Draw();
#endif


            _spriteBatch.End();

            if (Player.IsDead)
                DrawGameOver();

            // Timer und Todeszähler oben rechts, über allem anderen
            _hud.Draw(_spriteBatch, _gameTimer.Elapsed, Player.Deaths, Player.IsDead);

            base.Draw(gameTime);
        }
    }
}