using System.Collections.Generic;

public interface IItem
{
    decimal Price();
    void Accept(Visitor visitor);
}

public class Product : IItem
{
    public string Name;
    private decimal price;
    public Product(string name, decimal price) { Name = name; this.price = price; }
    public decimal Price() { return price; }
    public void Accept(Visitor visitor) { visitor.VisitProduct(this); }
}

public class Box : IItem
{
    public List<IItem> Items = new List<IItem>();
    public decimal Price()
    {
        decimal sum = 0;
        foreach (IItem item in Items) sum += item.Price();
        return sum;
    }

    public void Accept(Visitor visitor)
    {
        visitor.VisitBox(this);
        foreach (IItem item in Items) item.Accept(visitor);
    }
}

public class Discount
{
    public decimal Percent;
    public void Accept(Visitor visitor) { visitor.VisitDiscount(this); }
}

public class Tax
{
    public decimal Percent;
    public void Accept(Visitor visitor) { visitor.VisitTax(this); }
}

public abstract class Visitor
{
    public decimal Total { get; protected set; }
    public abstract void VisitProduct(Product product);
    public abstract void VisitBox(Box box);
    public virtual void VisitDiscount(Discount discount) { }
    public virtual void VisitTax(Tax tax) { }
}

public class DeliveryCostCalculator : Visitor
{
    public override void VisitProduct(Product product) { Total += 30; }
    public override void VisitBox(Box box) { Total += 15; }
}

public class TaxCalculator : Visitor
{
    private decimal rate;
    private decimal discountRate;
    public override void VisitTax(Tax tax) { rate = tax.Percent / 100; }
    public override void VisitDiscount(Discount discount) { discountRate = discount.Percent / 100; }
    public override void VisitProduct(Product product)
    {
        Total += product.Price() * (1 - discountRate) * rate;
    }
    // Стоимость вложенных товаров уже учитывается при обходе.
    public override void VisitBox(Box box) { }
}
