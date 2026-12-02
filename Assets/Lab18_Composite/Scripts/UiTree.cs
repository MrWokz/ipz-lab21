using System.Collections.Generic;
using UnityEngine;

namespace Lab18
{
    /// <summary>Самостійна робота: елементи UI як дерево Composite (кнопки, панелі, текст) з Show/Hide гілок.</summary>
    public abstract class UiElement
    {
        public string Name { get; }
        public bool Visible { get; private set; } = true;
        protected UiElement(string name) { Name = name; }

        public virtual void Show() { Visible = true; }
        public virtual void Hide() { Visible = false; }

        /// <summary>Малює елемент (IMGUI) і повертає наступну вільну позицію по вертикалі.</summary>
        public abstract int Draw(int x, int y);
    }

    public class UiLabel : UiElement
    {
        public UiLabel(string name) : base(name) { }
        public override int Draw(int x, int y)
        {
            if (!Visible) return y;
            GUI.Label(new Rect(x, y, 300, 22), "[Text] " + Name);
            return y + 22;
        }
    }

    public class UiButton : UiElement
    {
        public UiButton(string name) : base(name) { }
        public override int Draw(int x, int y)
        {
            if (!Visible) return y;
            if (GUI.Button(new Rect(x, y, 200, 24), "[Button] " + Name)) Debug.Log("Click: " + Name);
            return y + 26;
        }
    }

    public class UiPanel : UiElement
    {
        private readonly List<UiElement> children = new List<UiElement>();
        public UiPanel(string name) : base(name) { }

        public UiPanel Add(UiElement child) { children.Add(child); return this; }

        // Show/Hide застосовується до всієї гілки рекурсивно.
        public override void Show()
        {
            base.Show();
            foreach (var c in children) c.Show();
        }

        public override void Hide()
        {
            base.Hide();
            foreach (var c in children) c.Hide();
        }

        public override int Draw(int x, int y)
        {
            if (!Visible) return y;
            GUI.Label(new Rect(x, y, 300, 22), "[Panel] " + Name);
            y += 22;
            foreach (var c in children) y = c.Draw(x + 20, y);
            return y;
        }
    }
}
