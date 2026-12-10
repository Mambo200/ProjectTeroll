using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Objects.Collider;
using Teroll.Worlds;

namespace Teroll.Objects
{
    /// <summary>
    /// Ein freistehender Trigger: ein leeres GameObject, das nur einen TriggerComponent trägt.
    /// Gedacht für Bereiche, die an keinem anderen Objekt hängen (Checkpoints, unsichtbare Zonen für Troll-Momente).
    /// Für einen Trigger an einem bestehenden Objekt fügst du diesem direkt einen TriggerComponent hinzu.
    ///
    /// Beispiel:
    ///   var t = new Trigger(new Vector2(300, 500), 64, 64);
    ///   t.TriggerOnce = true;
    ///   t.Entered = (player, level) => { ... };
    /// </summary>
    public class Trigger : GameObject
    {
        /// <summary>Der eigentliche Trigger-Bereich (für Offset, FollowsOwner und weitere Einstellungen).</summary>
        public TriggerComponent Zone { get; }

        public int Width { get => Zone.Width; set => Zone.Width = value; }
        public int Height { get => Zone.Height; set => Zone.Height = value; }

        /// <summary>Bereich des Triggers in Weltkoordinaten.</summary>
        public Rectangle Area => Zone.Area;

        /// <summary>Wenn true, lösen Entered und Stayed nur beim ersten Betreten aus (bis zum nächsten Reset).</summary>
        public bool TriggerOnce { get => Zone.TriggerOnce; set => Zone.TriggerOnce = value; }

        /// <summary>Zeichnet den Bereich halbtransparent. Hilfreich beim Testen unsichtbarer Trigger.</summary>
        public bool ShowArea { get => Zone.ShowArea; set => Zone.ShowArea = value; }

        public Action<Player, Level>? Entered;   // einmal beim Betreten
        public Action<Player, Level>? Stayed;    // jedes Frame, solange der Spieler drin ist
        public Action<Player, Level>? Exited;    // einmal beim Verlassen

        public Trigger(Vector2 position, int width = 32, int height = 32)
        {
            Position = position;

            CollisionSides = CollisionSide.None;
            CollidesWithProjectiles = false;

            Zone = AddComponent(new TriggerComponent(width, height));
            Zone.Entered = (player, level) => OnPlayerEnter(player, level);
            Zone.Stayed = (player, level) => OnPlayerStay(player, level);
            Zone.Exited = (player, level) => OnPlayerExit(player, level);
        }

        protected virtual void OnPlayerEnter(Player player, Level level) => Entered?.Invoke(player, level);
        protected virtual void OnPlayerStay(Player player, Level level) => Stayed?.Invoke(player, level);
        protected virtual void OnPlayerExit(Player player, Level level) => Exited?.Invoke(player, level);
    }
}