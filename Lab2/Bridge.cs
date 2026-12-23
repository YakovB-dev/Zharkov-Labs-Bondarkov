using System;
using System.IO;
using System.Collections.Generic;

public interface ILogWriter
{
    void Write(string line);
}

public class MemoryWriter : ILogWriter
{
    public List<string> Lines = new List<string>();
    public void Write(string line) { Lines.Add(line); }
}

public class FileWriter : ILogWriter
{
    public string Path;
    public FileWriter(string path) { Path = path; }
    public void Write(string line)
    {
        File.AppendAllText(Path, line + Environment.NewLine);
    }
}

// Вид события и место записи меняются независимо.
public abstract class ShopLogger
{
    private ILogWriter writer;
    protected ShopLogger(ILogWriter writer) { this.writer = writer; }
    protected abstract string EventName();

    public string Log(string message)
    {
        string line = DateTime.Now.ToString("HH:mm:ss") + " • " + EventName() + " • " + message;
        writer.Write(line);
        return line;
    }
}

public class OrderLogger : ShopLogger
{
    public OrderLogger(ILogWriter writer) : base(writer) { }
    protected override string EventName() { return "Заказ"; }
}

public class PaymentLogger : ShopLogger
{
    public PaymentLogger(ILogWriter writer) : base(writer) { }
    protected override string EventName() { return "Оплата"; }
}
