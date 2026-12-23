public interface IRoad
{
    string Name { get; }
}

public class Road : IRoad
{
    public string Name { get; private set; }
    public Road(string name) { Name = name; }
}

public abstract class Transport
{
    public abstract string Drive(IRoad road);
}

public class Car : Transport
{
    public override string Drive(IRoad road)
    {
        return "Машина едет. Маршрут — " + road.Name;
    }
}

public class Donkey
{
    public string Name = "Иа";
    public string Eat() { return Name + " съел морковь."; }
}

// Клиент вызывает Drive, хотя у осла такого метода нет.
public class Saddle : Transport
{
    private Donkey donkey;
    public Saddle(Donkey donkey) { this.donkey = donkey; }

    public override string Drive(IRoad road)
    {
        return donkey.Eat() + " Всадник едет верхом. Маршрут — " + road.Name;
    }
}
