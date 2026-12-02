using System.Collections.Generic;
using UnityEngine;

namespace Lab18
{
    /// <summary>Component: спільний інтерфейс для листків і контейнерів.</summary>
    public interface IGameComponent
    {
        void Render(int depth = 0);
    }

    public abstract class Leaf : IGameComponent
    {
        public abstract string Name { get; }

        public void Render(int depth = 0) => Debug.Log(new string(' ', depth * 2) + "Render " + Name);
    }

    public class Enemy : Leaf { public override string Name => "Enemy"; }
    public class Tree : Leaf { public override string Name => "Tree"; }
    public class Building : Leaf { public override string Name => "Building"; }

    /// <summary>Composite: містить інші компоненти (в тому числі інші групи) і обробляє їх рекурсивно.</summary>
    public class Group : IGameComponent
    {
        private readonly string title;
        private readonly List<IGameComponent> children = new List<IGameComponent>();

        public Group(string title = "Group") { this.title = title; }

        public void Add(IGameComponent component) => children.Add(component);
        public void Remove(IGameComponent component) => children.Remove(component);

        public void Render(int depth = 0)
        {
            Debug.Log(new string(' ', depth * 2) + "Render " + title + ":");
            foreach (var child in children)
                child.Render(depth + 1);
        }
    }
}
