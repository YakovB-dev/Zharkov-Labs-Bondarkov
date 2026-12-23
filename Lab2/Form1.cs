using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

public class Form1 : Form
{
    TabControl tabs = new TabControl();
    string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lab2");

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Form1());
    }

    public Form1()
    {
        Text = "Лабораторная № 2 • Структурные паттерны";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(740, 410);
        StartPosition = FormStartPosition.CenterScreen;
        Directory.CreateDirectory(folder);
        tabs.Dock = DockStyle.Fill;
        Controls.Add(tabs);
        Warehouse();
        Travel();
        Journal();
        Databases();
        Delivery();
        Library();
        Reports();
    }

    TabPage Page(string name, string title)
    {
        TabPage page = new TabPage(name);
        page.AutoScroll = true;
        tabs.TabPages.Add(page);
        Label label = new Label();
        label.Text = title;
        label.AutoSize = true;
        label.Location = new Point(20, 20);
        page.Controls.Add(label);
        return page;
    }

    ComboBox ListBoxFor(TabPage page, int x, params string[] options)
    {
        ComboBox list = new ComboBox();
        list.DropDownStyle = ComboBoxStyle.DropDownList;
        list.Items.AddRange(options);
        list.SelectedIndex = 0;
        list.SetBounds(x, 65, 210, 30);
        page.Controls.Add(list);
        return list;
    }

    TextBox Output(TabPage page)
    {
        TextBox box = new TextBox();
        box.Multiline = true;
        box.ReadOnly = true;
        box.ScrollBars = ScrollBars.Vertical;
        box.SetBounds(20, 135, 680, 205);
        page.Controls.Add(box);
        return box;
    }

    void AddButton(TabPage page, string text, int x, int y, EventHandler click)
    {
        Button button = new Button();
        button.Text = text;
        button.SetBounds(x, y, 210, 36);
        button.Click += click;
        page.Controls.Add(button);
    }

    void Warehouse()
    {
        TabPage page = Page("Composite", "Склад. Выберите заказ или коробку и добавьте в неё товар или коробку.");
        Order order = new Order();
        TreeView tree = new TreeView();
        tree.SetBounds(20, 65, 430, 225);
        tree.HideSelection = false;
        page.Controls.Add(tree);
        TreeNode root = tree.Nodes.Add("Заказ");
        root.Tag = order.Items;
        tree.SelectedNode = root;

        ComboBox products = ListBoxFor(page, 480, "Чай", "Кофе", "Сахар");
        int[] prices = { 150, 400, 90 };
        Label total = new Label();
        total.SetBounds(20, 305, 430, 35);
        total.Text = "Итого 0 руб.";
        page.Controls.Add(total);

        AddButton(page, "Добавить товар", 480, 115, delegate {
            TreeNode node = tree.SelectedNode;
            Product item = new Product(products.Text, prices[products.SelectedIndex]);
            List<IItem> items = (List<IItem>)node.Tag;
            items.Add(item);
            node.Nodes.Add(item.Name + " — " + item.Price() + " руб.");
            node.Expand();
            total.Text = "Итого " + order.Total() + " руб.";
        });
        AddButton(page, "Добавить коробку", 480, 165, delegate {
            TreeNode node = tree.SelectedNode;
            Box box = new Box();
            List<IItem> items = (List<IItem>)node.Tag;
            items.Add(box);
            TreeNode child = node.Nodes.Add("Коробка");
            child.Tag = box.Items;
            node.Expand();
            tree.SelectedNode = child;
        });
        // У товара нет списка содержимого.
        tree.BeforeSelect += delegate(object sender, TreeViewCancelEventArgs e) {
            if (e.Node.Tag == null) e.Cancel = true;
        };
        AddButton(page, "Очистить заказ", 480, 255, delegate {
            tree.SelectedNode = root;
            root.Nodes.Clear();
            order.Items.Clear();
            total.Text = "Итого 0 руб.";
        });
    }

    void Travel()
    {
        TabPage page = Page("Adapter", "Транспорт. Выберите способ передвижения и дорогу.");
        ComboBox type = ListBoxFor(page, 20, "Машина", "Осёл с седлом");
        ComboBox road = ListBoxFor(page, 245, "Просёлочная дорога", "Горная дорога");
        TextBox result = Output(page);
        AddButton(page, "Ехать", 480, 60, delegate {
            Transport transport;
            if (type.SelectedIndex == 0) transport = new Car();
            else transport = new Saddle(new Donkey());
            result.Text = transport.Drive(new Road(road.Text));
        });
    }

    void Journal()
    {
        TabPage page = Page("Bridge", "Журнал магазина. Выберите событие и место записи.");
        ComboBox type = ListBoxFor(page, 20, "Заказ", "Оплата");
        ComboBox target = ListBoxFor(page, 245, "В память", "В файл");
        MemoryWriter memory = new MemoryWriter();
        FileWriter file = new FileWriter(Path.Combine(folder, "shop.log"));
        TextBox result = Output(page);
        AddButton(page, "Записать событие", 480, 60, delegate {
            ILogWriter writer = memory;
            if (target.SelectedIndex == 1) writer = file;
            ShopLogger logger;
            if (type.SelectedIndex == 0) logger = new OrderLogger(writer);
            else logger = new PaymentLogger(writer);
            try
            {
                logger.Log(type.SelectedIndex == 0 ? "Заказ создан" : "Платёж получен");
                if (writer == memory) result.Lines = memory.Lines.ToArray();
                else result.Text = file.Path + Environment.NewLine + File.ReadAllText(file.Path);
                result.SelectionStart = result.TextLength;
                result.ScrollToCaret();
            }
            catch (Exception ex) { result.Text = ex.Message; }
        });
    }

    void Databases()
    {
        TabPage page = Page("Facade", "Новый клиент и заказ. Укажите сумму заказа в рублях.");
        NumericUpDown amount = new NumericUpDown();
        amount.SetBounds(20, 65, 210, 30);
        amount.Minimum = 1;
        amount.Maximum = 1000000;
        amount.Value = 500;
        page.Controls.Add(amount);
        ShopFacade shop = new ShopFacade(folder);
        TextBox result = Output(page);
        AddButton(page, "Создать заказ", 245, 60, delegate {
            try { result.Text = shop.CreateOrder((int)amount.Value) + "\r\n\r\n" + folder; }
            catch (Exception ex) { result.Text = ex.Message; }
        });
    }

    void Delivery()
    {
        TabPage page = Page("Decorator", "Доставка заказа. Сравните обычный и срочный варианты.");
        ComboBox type = ListBoxFor(page, 20, "Курьер", "Почта", "Самовывоз");
        CheckBox express = new CheckBox();
        express.Text = "Экспресс (+250 руб.)";
        express.SetBounds(245, 65, 220, 30);
        page.Controls.Add(express);
        TextBox result = Output(page);
        AddButton(page, "Рассчитать", 480, 60, delegate {
            DeliverySystem delivery;
            if (type.SelectedIndex == 0) delivery = new Courier();
            else if (type.SelectedIndex == 1) delivery = new Post();
            else delivery = new Pickup();
            if (express.Checked) delivery = new ExpressDeliverySystem(delivery);
            result.Text = delivery.Name() + "\r\nСтоимость, руб. " + delivery.Cost() +
                "\r\nСрок в днях — " + delivery.Days() + "\r\n" + delivery.Track();
        });
    }

    void Library()
    {
        TabPage page = Page("Flyweight", "Библиотека. Добавьте несколько экземпляров одной книги.");
        ComboBox title = ListBoxFor(page, 20, "Капитанская дочка", "Ревизор", "Война и мир");
        BookCache cache = new BookCache();
        List<BookCopy> copies = new List<BookCopy>();
        TextBox result = Output(page);
        AddButton(page, "Добавить экземпляр", 245, 60, delegate {
            BookInfo info = cache.Get(title.Text);
            copies.Add(new BookCopy(copies.Count + 1, info));
            result.Text = "Экземпляров — " + copies.Count + ". Общих карточек — " + cache.Count + "\r\n";
            foreach (BookCopy book in copies)
                result.AppendText("\r\n№ " + book.Number + "  " + book.Info.Title);
        });
    }

    void Reports()
    {
        TabPage page = Page("Proxy", "Доступ к отчёту. Сравните права гостя и администратора.");
        ComboBox role = ListBoxFor(page, 20, "Гость", "Администратор");
        TextBox result = Output(page);
        AddButton(page, "Открыть отчёт", 245, 60, delegate {
            ReportProxy proxy = new ReportProxy(role.SelectedIndex == 1);
            ReportService service = (ReportService)proxy.GetTransparentProxy();
            try { result.Text = service.ReadReport(); }
            catch (UnauthorizedAccessException ex) { result.Text = ex.Message; }
        });
    }
}
