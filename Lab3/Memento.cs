using System.Collections.Generic;

public class Memento
{
    private List<string> saved;
    public Memento(List<string> items) { saved = new List<string>(items); }
    public List<string> Copy() { return new List<string>(saved); }
}

public class ShoppingCart
{
    private List<string> items = new List<string>();
    public void Add(string item) { items.Add(item); }
    public bool Remove(string item) { return items.Remove(item); }
    public Memento Save() { return new Memento(items); }
    public void Restore(Memento state) { items = state.Copy(); }
    public override string ToString()
    {
        if (items.Count == 0) return "Корзина пуста.";
        return string.Join(", ", items);
    }
}

public class Caretaker
{
    private Stack<Memento> history = new Stack<Memento>();
    public void Save(Memento state) { history.Push(state); }
    public bool Undo(ShoppingCart cart)
    {
        if (history.Count == 0) return false;
        cart.Restore(history.Pop());
        return true;
    }
}
