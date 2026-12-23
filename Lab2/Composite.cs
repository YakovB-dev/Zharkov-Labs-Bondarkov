using System.Collections.Generic;

public interface IItem
{
    decimal Price();
}

public class Product : IItem
{
    public string Name;
    private decimal price;

    public Product(string name, decimal price)
    {
        Name = name;
        this.price = price;
    }

    public decimal Price() { return price; }
}

public class Box : IItem
{
    public List<IItem> Items = new List<IItem>();

    public decimal Price()
    {
        decimal sum = 0;
        // Вложенные коробки сами считают своё содержимое.
        foreach (IItem item in Items)
            sum += item.Price();
        return sum;
    }
}

public class Order
{
    public List<IItem> Items = new List<IItem>();

    public decimal Total()
    {
        decimal sum = 0;
        foreach (IItem item in Items)
            sum += item.Price();
        return sum;
    }
}
