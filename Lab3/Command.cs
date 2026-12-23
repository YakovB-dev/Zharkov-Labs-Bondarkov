using System.Collections.Generic;

public abstract class Command
{
    protected Elevator lift = Elevator.Instance;
    private int floor;
    private bool open;

    public bool Execute()
    {
        floor = lift.CurrentFloor;
        open = lift.DoorsOpen;
        Action();
        return floor != lift.CurrentFloor || open != lift.DoorsOpen;
    }

    protected abstract void Action();

    public void Undo()
    {
        lift.DoorsOpen = false;
        lift.Move(floor);
        lift.DoorsOpen = open;
    }
}

public class MoveUpCommand : Command
{
    protected override void Action() { lift.Move(lift.CurrentFloor + 1); }
}
public class MoveDownCommand : Command
{
    protected override void Action() { lift.Move(lift.CurrentFloor - 1); }
}
public class OpenDoorCommand : Command
{
    protected override void Action() { lift.DoorsOpen = true; }
}
public class CloseDoorCommand : Command
{
    protected override void Action() { lift.DoorsOpen = false; }
}

public class CommandHistory
{
    // Последний элемент списка — вершина стека.
    private List<Command> commands = new List<Command>();
    public int Count { get { return commands.Count; } }
    public void SaveCommand(Command command) { commands.Add(command); }
    public Command GetCommand(int index) { return commands[index]; }
    public void ClearHistory() { commands.Clear(); }
    public void RemoveLast() { commands.RemoveAt(Count - 1); }
}

public class LiftControl
{
    public CommandHistory History = new CommandHistory();

    public string Run(Command command)
    {
        if (!command.Execute()) return "Действие невозможно или уже выполнено.";
        History.SaveCommand(command);
        return "Выполнено " + command.GetType().Name;
    }

    public string Undo()
    {
        if (History.Count == 0) return "История пуста.";
        Command last = History.GetCommand(History.Count - 1);
        last.Undo();
        History.RemoveLast();
        return "Отменено " + last.GetType().Name;
    }
}
