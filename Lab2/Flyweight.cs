using System.Collections.Generic;

// Для всех экземпляров одного издания общая карточка книги.
public class BookInfo
{
    public readonly string Title;
    public BookInfo(string title) { Title = title; }
}

public class BookCache
{
    private Dictionary<string, BookInfo> books = new Dictionary<string, BookInfo>();
    public int Count { get { return books.Count; } }

    public BookInfo Get(string title)
    {
        if (!books.ContainsKey(title))
            books.Add(title, new BookInfo(title));
        return books[title];
    }
}

public class BookCopy
{
    public int Number;
    public BookInfo Info;
    public BookCopy(int number, BookInfo info)
    {
        Number = number;
        Info = info;
    }
}
