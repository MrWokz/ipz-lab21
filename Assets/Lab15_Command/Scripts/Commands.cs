using System.Collections.Generic;
using UnityEngine;

namespace Lab15
{
    public interface ICommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }

    /// <summary>Рух гравця на вектор; Undo повертає назад.</summary>
    public class MoveCommand : ICommand
    {
        private readonly Transform player;
        private readonly Vector3 direction;

        public MoveCommand(Transform player, Vector3 direction)
        {
            this.player = player;
            this.direction = direction;
        }

        public string Description => $"Move {direction}";
        public void Execute() => player.position += direction;
        public void Undo() => player.position -= direction;
    }

    /// <summary>Самостійна робота: видалення об'єкта з можливістю відновлення.</summary>
    public class DeleteCommand : ICommand
    {
        private readonly GameObject target;
        public DeleteCommand(GameObject target) { this.target = target; }

        public string Description => "Delete " + target.name;
        public void Execute() => target.SetActive(false); // "м'яке" видалення — дозволяє відновити
        public void Undo() => target.SetActive(true);
    }

    /// <summary>Самостійна робота: малювання штриха (лінії) з можливістю скасування.</summary>
    public class DrawStrokeCommand : ICommand
    {
        private readonly GameObject stroke;
        public DrawStrokeCommand(GameObject stroke) { this.stroke = stroke; }

        public string Description => "Draw " + stroke.name;
        public void Execute() => stroke.SetActive(true);
        public void Undo() => stroke.SetActive(false);
    }

    /// <summary>Invoker: виконує команди та зберігає історію (Undo/Redo).</summary>
    public class CommandInvoker
    {
        private readonly Stack<ICommand> history = new Stack<ICommand>();
        private readonly Stack<ICommand> redoStack = new Stack<ICommand>();

        public IEnumerable<ICommand> History => history;
        public int Count => history.Count;

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            history.Push(command);
            redoStack.Clear(); // нова дія робить попередній Redo недійсним
            Debug.Log("[Command] Execute: " + command.Description);
        }

        public void UndoLast()
        {
            if (history.Count == 0) return;
            var cmd = history.Pop();
            cmd.Undo();
            redoStack.Push(cmd);
            Debug.Log("[Command] Undo: " + cmd.Description);
        }

        public void RedoLast()
        {
            if (redoStack.Count == 0) return;
            var cmd = redoStack.Pop();
            cmd.Execute();
            history.Push(cmd);
            Debug.Log("[Command] Redo: " + cmd.Description);
        }

        public void ClearHistory()
        {
            history.Clear();
            redoStack.Clear();
            Debug.Log("[Command] History cleared");
        }
    }
}
