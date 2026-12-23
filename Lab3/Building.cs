using System.Collections.Generic;

public sealed class Elevator
{
    public static readonly Elevator Instance = new Elevator();
    private Elevator() { }
    public int CurrentFloor { get; private set; } = 1;

    public bool DoorsOpen { get; set; }

    public void Move(int number)
    {
        if (!DoorsOpen && number >= 1 && number <= Building.Instance.Floors.Count)
            CurrentFloor = number;
    }
}

public class Floor
{
    public int Number;
    public List<string> Rooms = new List<string>();
    // На каждом этаже ссылка на один и тот же лифт.
    public readonly Elevator Lift = Elevator.Instance;

    public Floor(int number)
    {
        Number = number;
        for (int i = 1; i <= 3; i++)
            Rooms.Add("Помещение " + (number * 100 + i));
    }
}

public sealed class Building
{
    public static readonly Building Instance = new Building();
    public readonly List<Floor> Floors = new List<Floor>();

    private Building()
    {
        for (int i = 1; i <= 5; i++)
            Floors.Add(new Floor(i));
    }
}
