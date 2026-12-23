using System;
using System.IO;
using System.Runtime.InteropServices;

// Минимальный доступ к встроенной SQLite в Windows 10/11.
class Database
{
    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
    static extern int sqlite3_open16(string path, out IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern int sqlite3_exec(IntPtr db, string sql, IntPtr callback, IntPtr data, IntPtr error);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern long sqlite3_last_insert_rowid(IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    static extern int sqlite3_close(IntPtr db);

    private string path;
    public Database(string path) { this.path = path; }

    public long Execute(string sql)
    {
        IntPtr db;
        int code = sqlite3_open16(path, out db);
        try
        {
            if (code != 0)
                throw new IOException("Не удалось открыть " + path);
            if (sqlite3_exec(db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero) != 0)
                throw new IOException("Ошибка записи в " + path);
            return sqlite3_last_insert_rowid(db);
        }
        finally
        {
            if (db != IntPtr.Zero) sqlite3_close(db);
        }
    }
}

class CustomerContext
{
    private Database db;
    public CustomerContext(string folder)
    {
        db = new Database(Path.Combine(folder, "customers.db"));
    }

    public long Add()
    {
        return db.Execute("CREATE TABLE IF NOT EXISTS Customers(id INTEGER PRIMARY KEY, created TEXT);" +
                          "INSERT INTO Customers(created) VALUES(datetime('now'));");
    }
}

class OrderContext
{
    private Database db;
    public OrderContext(string folder)
    {
        db = new Database(Path.Combine(folder, "orders.db"));
    }

    public long Add(long customerId, int amount)
    {
        return db.Execute("CREATE TABLE IF NOT EXISTS Orders(id INTEGER PRIMARY KEY, customerId INTEGER, amount INTEGER);" +
                          "INSERT INTO Orders(customerId, amount) VALUES(" + customerId + "," + amount + ");");
    }
}

// Форма обращается только к этому классу.
public class ShopFacade
{
    private CustomerContext customers;
    private OrderContext orders;

    public ShopFacade(string folder)
    {
        customers = new CustomerContext(folder);
        orders = new OrderContext(folder);
    }

    public string CreateOrder(int amount)
    {
        long customer = customers.Add();
        long order = orders.Add(customer, amount);
        return "Клиент № " + customer + " (customers.db)\r\nЗаказ № " + order +
               " (orders.db) на сумму " + amount + " руб.";
    }
}
