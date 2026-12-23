using System;
using System.Drawing;
using System.Windows.Forms;

public class Form1 : Form
{
    TabControl tabs = new TabControl();
    Label articleInfo, order, original, copy, floorInfo;
    ComboBox movies, audio, subtitles, floors;
    Random random = new Random();
    Figure figure;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Form1());
    }

    public Form1()
    {
        Text = "Лабораторная № 1 • Порождающие паттерны";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(560, 365);
        StartPosition = FormStartPosition.CenterScreen;
        tabs.Dock = DockStyle.Fill;
        Controls.Add(tabs);
        ArticleTab();
        CinemaTab();
        FiguresTab();
        LiftTab();
    }

    // Эти три метода помогают не повторять настройки элементов формы.
    Label Caption(TabPage page, string text, int x, int y)
    {
        Label label = new Label();
        label.Text = text;
        label.AutoSize = true;
        label.Location = new Point(x, y);
        page.Controls.Add(label);
        return label;
    }

    void AddButton(TabPage page, string text, int x, int y, EventHandler click)
    {
        Button button = new Button();
        button.Text = text;
        button.SetBounds(x, y, 225, 38);
        button.Click += click;
        page.Controls.Add(button);
    }

    ComboBox AddList(TabPage page, string title, int y, string[] items)
    {
        Caption(page, title, 22, y + 3);
        ComboBox list = new ComboBox();
        list.DropDownStyle = ComboBoxStyle.DropDownList;
        list.SetBounds(180, y, 290, 28);
        list.Items.AddRange(items);
        list.SelectedIndex = 0;
        page.Controls.Add(list);
        return list;
    }

    void ArticleTab()
    {
        TabPage page = new TabPage("Статья");
        tabs.TabPages.Add(page);
        Caption(page, "Формат статьи в TXT (UTF-8)\n\n1. Заголовок\n2. Фамилии через запятую\n3. Текст в одну или несколько строк\n4. SHA-256 текста", 22, 20);
        AddButton(page, "Открыть TXT и проверить", 22, 175, ConvertClick);
        articleInfo = Caption(page, "После проверки выберите, куда сохранить JSON.", 22, 230);
        articleInfo.MaximumSize = new Size(495, 85);
    }

    void ConvertClick(object sender, EventArgs e)
    {
        OpenFileDialog open = new OpenFileDialog();
        open.Filter = "Статья (*.txt)|*.txt";
        if (open.ShowDialog() != DialogResult.OK) return;
        try
        {
            Converter converter = new Converter();
            Article article = converter.Read(open.FileName);
            articleInfo.Text = "Хеш верный. Статья «" + article.Title + "»";
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "JSON (*.json)|*.json";
            save.FileName = "article.json";
            if (save.ShowDialog() == DialogResult.OK)
            {
                converter.Save(article, save.FileName);
                articleInfo.Text = "Хеш верный. Файл JSON сохранён.";
            }
        }
        catch (Exception error)
        {
            articleInfo.Text = error.Message;
        }
    }

    void CinemaTab()
    {
        TabPage page = new TabPage("Кинопрокат");
        tabs.TabPages.Add(page);
        string[] languages = { "Русский", "Английский" };
        movies = AddList(page, "Фильм", 25, new string[] { "Интерстеллар", "Марсианин", "Начало" });
        audio = AddList(page, "Звук", 75, languages);
        subtitles = AddList(page, "Субтитры", 125, languages);
        audio.SelectedIndexChanged += LanguageChanged;
        subtitles.SelectedIndexChanged += LanguageChanged;
        AddButton(page, "Заказать фильм", 22, 175, OrderClick);
        order = Caption(page, "", 22, 225);
    }

    void LanguageChanged(object sender, EventArgs e)
    {
        ComboBox changed = (ComboBox)sender;
        audio.SelectedIndex = changed.SelectedIndex;
        subtitles.SelectedIndex = changed.SelectedIndex;
    }

    void OrderClick(object sender, EventArgs e)
    {
        IMovieFactory factory;
        if (audio.SelectedIndex == 0)
            factory = new RussianFactory();
        else
            factory = new EnglishFactory();

        Audio track = factory.CreateAudio();
        Subtitles text = factory.CreateSubtitles();
        order.Text = "Заказ оформлен. Фильм «" + movies.Text + "»\nЗвук — " +
            track.Language + "\nСубтитры — " + text.Language;
    }

    void FiguresTab()
    {
        TabPage page = new TabPage("Фигуры");
        tabs.TabPages.Add(page);
        AddButton(page, "Новая фигура", 22, 25, NewClick);
        AddButton(page, "Создать копию", 275, 25, CopyClick);
        Caption(page, "Оригинал", 22, 85);
        Caption(page, "Копия", 275, 85);
        original = Caption(page, "", 22, 120);
        copy = Caption(page, "", 275, 120);
        original.Font = copy.Font = new Font("Consolas", 22);
        Caption(page, "Обычная фигура занимает 4 клетки, суперфигура — 5 или 6.", 22, 265);
        NewClick(this, EventArgs.Empty);
    }

    string Draw(Figure item)
    {
        return string.Join("\n", item.Rows).Replace('X', '■');
    }

    void NewClick(object sender, EventArgs e)
    {
        FigureFactory factory;
        if (random.Next(5) == 0)
            factory = new SuperFactory();
        else
            factory = new NormalFactory();
        figure = factory.Create();
        original.Text = Draw(figure);
        copy.Text = "";
    }

    void CopyClick(object sender, EventArgs e)
    {
        Figure second = figure.Copy();
        copy.Text = Draw(second);
    }

    void LiftTab()
    {
        TabPage page = new TabPage("Лифт");
        tabs.TabPages.Add(page);
        floors = AddList(page, "Куда едем?", 25, new string[] { "1", "2", "3", "4", "5" });
        AddButton(page, "Поехать", 22, 80, MoveClick);
        floorInfo = Caption(page, "", 22, 145);
        MoveClick(this, EventArgs.Empty);
    }

    void MoveClick(object sender, EventArgs e)
    {
        Floor floor = Building.Instance.Floors[floors.SelectedIndex];
        floor.Lift.Move(floor.Number);
        floorInfo.Text = "Лифт на этаже " + floor.Lift.CurrentFloor +
            "\n\n" + string.Join("\n", floor.Rooms);
    }
}
