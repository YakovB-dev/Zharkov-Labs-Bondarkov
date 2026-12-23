using System.Collections.Generic;

public sealed class Elevator
{
    // Создаем один лифт для всего здания
    public static readonly Elevator Instance = new Elevator();
    private Elevator() { }

    // Изначально лифт находится на первом этаже
    public int CurrentFloor { get; private set; } = 1;

    public void Move(int number)
    {
        // Проверяем, существует ли такой этаж
        if (number >= 1 && number <= Building.Instance.Floors.Count)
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
        // Добавляем по 3 помещения на каждый этаж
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
        // Создаем 5 этажей в здании
        for (int i = 1; i <= 5; i++)
            Floors.Add(new Floor(i));
    }
}