using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Teroll.Worlds;

namespace Teroll.Objects
{
    public abstract class GameObject
    {
        public Vector2 Position;
        public bool IsActive = true;

        public virtual Rectangle Collider =>
            Rectangle.Empty;

        public CollisionSide CollisionSides { get; set; }
            = CollisionSide.All;

        /// <summary>
        /// Gibt an, ob Schüsse (Projektile) mit diesem Objekt kollidieren und dabei verschwinden.
        /// true: Der Schuss trifft das Objekt (Wand, Block, Gegner). false: Der Schuss fliegt hindurch.
        /// </summary>
        public bool CollidesWithProjectiles { get; set; } = true;

        /// <summary>Markiert das Objekt zum Entfernen. Das Level entfernt es nach dem Update-Durchlauf.</summary>
        public bool MarkedForRemoval = false;

        /// <summary>
        /// Wird aufgerufen, wenn ein Projektil dieses Objekt trifft (nur wenn CollidesWithProjectiles true ist).
        /// Gegner können hier später z. B. Schaden nehmen. Hier keine Objekte direkt aus Screen.Objects
        /// entfernen, stattdessen MarkedForRemoval setzen.
        /// </summary>
        public virtual void OnHitByProjectile(Projectile projectile) { }

        /// <summary>
        /// Zeichen-Ebene relativ zu den Tiles: BehindTiles = die Tiles verdecken das Objekt,
        /// InFrontOfTiles (Standard) = das Objekt liegt über den Tiles. Lässt sich zur Laufzeit ändern.
        /// </summary>
        public DrawLayer Layer = DrawLayer.InFrontOfTiles;

        /// <summary>Wann das Objekt aktiv ist (siehe ActivationMode). Standard: nur solange sein Screen aktiv ist.</summary>
        public ActivationMode Activation = ActivationMode.WhileScreenActive;

        /// <summary>
        /// Für ActivateOnScreenEnter: wurde das Objekt durch Betreten seines Screens aktiviert?
        /// Wird vom Level verwaltet.
        /// </summary>
        public bool Triggered = false;

        /// <summary>
        /// Weich zerstört (z. B. ein getroffener Gegner): Das Objekt wird nicht mehr aktualisiert, gezeichnet
        /// oder geprüft, bleibt aber im Screen und kommt nach einem Reset zurück. Im Gegensatz zu
        /// MarkedForRemoval, das das Objekt endgültig löscht.
        /// </summary>
        public bool IsDestroyed = false;

        /// <summary>
        /// In welchen Schwierigkeitsstufen das Objekt existiert. Ist die aktuelle Stufe nicht dabei,
        /// ist das Objekt nicht aktiv (kein Update, kein Zeichnen, keine Kollision). Standard: alle.
        /// </summary>
        public Difficulty Difficulties = Difficulty.All;

        private Vector2 _startPosition;
        private bool _startCaptured = false;

        // ---------------------------------------------------------
        //  KOMPONENTEN (z. B. TriggerComponent)
        // ---------------------------------------------------------
        public List<Component> Components { get; } = new List<Component>();

        /// <summary>Hängt eine Komponente an dieses Objekt. Das Level aktualisiert und zeichnet sie automatisch.</summary>
        public T AddComponent<T>(T component) where T : Component
        {
            component.Owner = this;
            Components.Add(component);

            if (_startCaptured)
                component.CaptureStart();

            return component;
        }

        public T? GetComponent<T>() where T : Component
        {
            foreach (var c in Components)
            {
                if (c is T match)
                    return match;
            }

            return null;
        }

        public void UpdateComponents(GameTime gameTime, Level level)
        {
            for (int i = 0; i < Components.Count; i++)
                Components[i].Update(gameTime, level);
        }

        public void DrawComponents(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < Components.Count; i++)
                Components[i].Draw(spriteBatch);
        }

        /// <summary>Merkt sich die aktuelle Position als Ausgangsposition (nur beim ersten Aufruf).</summary>
        public void CaptureStart()
        {
            if (_startCaptured)
                return;

            _startPosition = Position;
            _startCaptured = true;

            foreach (var c in Components)
                c.CaptureStart();
        }

        /// <summary>
        /// Setzt das Objekt in den Ausgangszustand zurück. Unterklassen mit eigenem Zustand
        /// (Timer, Phasen, Lebenspunkte ...) überschreiben die Methode und rufen base.Reset() auf.
        /// </summary>
        public virtual void Reset()
        {
            CaptureStart();
            Position = _startPosition;
            IsDestroyed = false;
            Triggered = false;

            foreach (var c in Components)
                c.Reset();
        }

        public virtual void Update(GameTime gameTime, Level level) { }
        public virtual void Draw(SpriteBatch spriteBatch) { }
    }
}