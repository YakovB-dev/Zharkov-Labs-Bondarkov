using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Runtime.Serialization.Json;

// Класс для хранения данных статьи
public class Article
{
    public string Title;
    public string[] Authors;
    public string Text;
    public string Hash;
}

// Класс для пошагового создания статьи
public class ArticleBuilder
{
    private Article article = new Article();

    public void SetTitle(string title)
    {
        article.Title = title.Trim();
    }

    public void SetAuthors(string line)
    {
        // Разделяем авторов по запятой и убираем лишние пробелы
        article.Authors = line.Split(',');
        for (int i = 0; i < article.Authors.Length; i++)
            article.Authors[i] = article.Authors[i].Trim();
    }

    public void SetText(string text)
    {
        article.Text = text;
    }

    public void SetHash(string hash)
    {
        article.Hash = hash.Trim().ToLowerInvariant();
    }

    public Article Build()
    {
        // Проверяем, все ли поля заполнены
        if (article.Title == "" || Array.IndexOf(article.Authors, "") >= 0 ||
            string.IsNullOrWhiteSpace(article.Text))
            throw new InvalidDataException("Заполните заголовок, авторов и текст.");

        // Хеш текста и сравниваем с хешем из файла
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(article.Text);
            string hash = BitConverter.ToString(sha.ComputeHash(bytes));
            if (hash.Replace("-", "").ToLowerInvariant() != article.Hash)
                throw new InvalidDataException("Хеш не совпадает. Проверьте текст статьи.");
        }
        return article;
    }
}

public class Converter
{
    public Article Read(string path)
    {
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        if (lines.Length < 4)
            throw new InvalidDataException("В файле должно быть хотя бы 4 строки.");

        ArticleBuilder builder = new ArticleBuilder();
        builder.SetTitle(lines[0]);
        builder.SetAuthors(lines[1]);
        // Между авторами и хешем может быть несколько строк.
        builder.SetText(string.Join("\n", lines, 2, lines.Length - 3));
        builder.SetHash(lines[lines.Length - 1]);
        return builder.Build();
    }

    public void Save(Article article, string path)
    {
        DataContractJsonSerializer json = new DataContractJsonSerializer(typeof(Article));
        using (FileStream file = File.Create(path))
            json.WriteObject(file, article);
    }
}