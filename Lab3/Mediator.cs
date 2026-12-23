using System.Collections.Generic;

public abstract class Mediator
{
    public abstract string Notify(Component sender, string text);
}

public abstract class Component
{
    private Mediator mediator;
    public List<string> Inbox = new List<string>();
    public abstract string Name { get; }
    protected Component(Mediator mediator) { this.mediator = mediator; }
    public string Send(string text) { return mediator.Notify(this, text); }

    public string Receive(string from, string text)
    {
        string line = from + " → " + Name + "   " + text;
        Inbox.Add(line);
        return line;
    }
}

public class Client : Component
{
    public Client(Mediator mediator) : base(mediator) { }
    public override string Name { get { return "Клиент"; } }
}
public class Manager : Component
{
    public Manager(Mediator mediator) : base(mediator) { }
    public override string Name { get { return "Менеджер"; } }
}
public class Warehouse : Component
{
    public Warehouse(Mediator mediator) : base(mediator) { }
    public override string Name { get { return "Склад"; } }
}

public class OrderMediator : Mediator
{
    public readonly Client Buyer;
    public readonly Manager Employee;
    public readonly Warehouse Store;

    public OrderMediator()
    {
        Buyer = new Client(this);
        Employee = new Manager(this);
        Store = new Warehouse(this);
    }

    public override string Notify(Component sender, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length > 120)
            return "Введите сообщение длиной от 1 до 120 символов.";
        if (sender == Buyer || sender == Store)
            return Employee.Receive(sender.Name, text);
        if (sender == Employee)
            return Buyer.Receive(sender.Name, text) + "\r\n" + Store.Receive(sender.Name, text);
        return "Неизвестный отправитель.";
    }
}
