using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects.Collider
{
    /// <summary>
    /// Ein Bereich an einem GameObject, der erkennt, wann der Spieler hineinläuft, darin bleibt und wieder hinausgeht.
    /// Ein Objekt kann beliebig viele davon haben:
    ///
    ///   platform.AddComponent(new TriggerComponent(32, 16)
    ///   {
    ///       Offset = new Vector2(0, -16),    // 16 Pixel über dem Objekt
    ///       Entered = (player, level) => { ... }
    ///   });
    ///
    /// FollowsOwner = true: Der Bereich bewegt sich mit dem Objekt (Position des Objekts plus Offset).
    /// FollowsOwner = false: Der Bereich ist an einer festen Stelle in der Welt verankert.
    /// Das lässt sich auch zur Laufzeit umschalten, der Bereich bleibt dann dort stehen, wo er gerade war.
    ///
    /// Nach einem Reset (Screen betreten, Respawn) wird zuerst nur der aktuelle Zustand gemerkt. Steht der Spieler dann
    /// schon im Bereich, löst Entered nicht aus. Trigger sollten daher nicht direkt am Screen-Rand liegen,
    /// wo der Spieler hineingeboren wird.
    /// </summary>
    public class TriggerComponent : Component
    {
        public int Width { get; set; }
        public int Height { get; set; }

        /// <summary>Verschiebung des Bereichs relativ zur Position des Besitzers (nur bei FollowsOwner).</summary>
        public Vector2 Offset;

        /// <summary>Wenn true, lösen Entered und Stayed nur beim ersten Betreten aus (bis zum nächsten Reset).</summary>
        public bool TriggerOnce = false;

        /// <summary>Zeichnet den Bereich halbtransparent. Hilfreich beim Testen unsichtbarer Trigger.</summary>
        public bool ShowArea = false;

        public Action<Player, Level>? Entered;   // einmal beim Betreten
        public Action<Player, Level>? Stayed;    // jedes Frame, solange der Spieler drin ist
        public Action<Player, Level>? Exited;    // einmal beim Verlassen

        // Verankerung
        private bool _followsOwner = true;
        private Vector2 _anchor;
        private bool _anchorCaptured = false;

        // Ausgangszustand
        private bool _startFollows = true;
        private Vector2 _startAnchor;

        // Auslöse-Zustand
        private bool _primed = false;
        private bool _inside = false;
        private bool _fired = false;

        public TriggerComponent(int width = 32, int height = 32)
        {
            Width = width;
            Height = height;
        }

        /// <summary>
        /// true: Der Bereich bewegt sich mit dem Besitzer. false: Er bleibt an einer festen Weltposition.
        /// Beim Umschalten auf false bleibt er an der aktuellen Stelle stehen.
        /// </summary>
        public bool FollowsOwner
        {
            get => _followsOwner;
            set
            {
                if (value == _followsOwner)
                    return;

                _followsOwner = value;

                if (!value)
                {
                    _anchorCaptured = false;
                    if (Owner != null)
                        EnsureAnchor();     // sonst beim ersten Zugriff, wenn der Besitzer bekannt ist
                }
            }
        }

        /// <summary>Verankert den Bereich an einer festen Weltposition (obere linke Ecke).</summary>
        public void AnchorAt(Vector2 worldPosition)
        {
            _followsOwner = false;
            _anchor = worldPosition;
            _anchorCaptured = true;
        }

        private void EnsureAnchor()
        {
            if (_anchorCaptured)
                return;

            _anchor = (Owner != null ? Owner.Position : Vector2.Zero) + Offset;
            _anchorCaptured = true;
        }

        /// <summary>Obere linke Ecke des Bereichs in Weltkoordinaten.</summary>
        public Vector2 WorldPosition
        {
            get
            {
                if (_followsOwner)
                    return Owner.Position + Offset;

                EnsureAnchor();
                return _anchor;
            }
        }

        /// <summary>Bereich in Weltkoordinaten.</summary>
        public Rectangle Area
        {
            get
            {
                Vector2 p = WorldPosition;
                return new Rectangle((int)p.X, (int)p.Y, Width, Height);
            }
        }

        public override void CaptureStart()
        {
            if (!_followsOwner)
                EnsureAnchor();

            _startFollows = _followsOwner;
            _startAnchor = _anchor;
        }

        public override void Reset()
        {
            _followsOwner = _startFollows;
            _anchor = _startAnchor;
            _anchorCaptured = !_startFollows;

            _primed = false;
            _inside = false;
            _fired = false;
        }

        public override void Update(GameTime gameTime, Level level)
        {
            Player player = Game1.Get.Player;

            // Ein toter Spieler löst nichts aus
            if (player.IsDead)
                return;

            bool overlap = player.Collider.Intersects(Area);

            // Erstes Update nach einem Reset: nur Zustand merken, nichts auslösen
            if (!_primed)
            {
                _primed = true;
                _inside = overlap;
                return;
            }

            bool canFire = !(TriggerOnce && _fired);

            if (overlap && !_inside && canFire)
            {
                _fired = true;
                Entered?.Invoke(player, level);
            }

            if (overlap && canFire)
                Stayed?.Invoke(player, level);

            if (!overlap && _inside)
                Exited?.Invoke(player, level);

            _inside = overlap;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (ShowArea)
                spriteBatch.Draw(Helper.TextureLibrary.Pixel, Area, Color.Magenta * 0.3f);
        }
    }
}