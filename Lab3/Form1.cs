using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
using Iterator;

public class Form1 : Form
{
    TabControl tabs = new TabControl();

    // Как добавить оплату криптовалютой:
    // 1. Создать файл Crypto.cs и класс Crypto : Strategy.PaymentStrategy.
    // 2. В ToString() вернуть название для списка.
    // 3. Реализовать ProcessPayment(decimal amount) и вернуть результат.
    // 4. Добавить открытый конструктор без параметров (или не писать конструктор).
    // 5. Пересобрать проект. Payments найдёт класс автоматически.
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Form1());
    }

    public Form1()
    {
        Text = "Лабораторная № 3 • Поведенческие паттерны";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(860, 500);
        StartPosition = FormStartPosition.CenterScreen;
        tabs.Dock = DockStyle.Fill;
        tabs.Multiline = true;
        Controls.Add(tabs);
        Payments();
        Notifications();
        Lift();
        Checkout();
        Products();
        Status();
        Cart();
        Costs();
        Messages();
        Returns();
    }

    // В каждой вкладке сверху кнопки, снизу поле результата.
    FlowLayoutPanel Page(string name, string title, out TextBox output)
    {
        TabPage page = new TabPage(name);
        tabs.TabPages.Add(page);
        page.Padding = new Padding(16);
        Label heading = new Label();
        heading.Text = title;
        heading.Dock = DockStyle.Top;
        heading.Height = 45;
        FlowLayoutPanel panel = new FlowLayoutPanel();
        panel.Dock = DockStyle.Top;
        panel.Height = 115;
        panel.AutoScroll = true;
        output = new TextBox();
        output.Multiline = true;
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Vertical;
        output.Dock = DockStyle.Fill;
        page.Controls.Add(output);
        page.Controls.Add(panel);
        page.Controls.Add(heading);
        return panel;
    }

    Button Add(FlowLayoutPanel panel, string text, EventHandler click)
    {
        Button button = new Button();
        button.Text = text;
        button.AutoSize = true;
        button.Padding = new Padding(6, 3, 6, 3);
        button.Click += click;
        panel.Controls.Add(button);
        return button;
    }

    ComboBox Choose(FlowLayoutPanel panel, params string[] choices)
    {
        ComboBox list = new ComboBox();
        list.Width = 210;
        list.DropDownStyle = ComboBoxStyle.DropDownList;
        list.Items.AddRange(choices);
        if (choices.Length > 0) list.SelectedIndex = 0;
        panel.Controls.Add(list);
        return list;
    }

    NumericUpDown Number(FlowLayoutPanel panel, int value, int max)
    {
        NumericUpDown input = new NumericUpDown();
        input.Minimum = 1;
        input.Maximum = max;
        input.Value = value;
        panel.Controls.Add(input);
        return input;
    }

    CheckBox Check(FlowLayoutPanel panel, string text)
    {
        CheckBox box = new CheckBox();
        box.AutoSize = true;
        box.Text = text;
        panel.Controls.Add(box);
        return box;
    }

    void Payments()
    {
        TextBox log;
        var panel = Page("Strategy", "Оплата заказа. Укажите сумму в рублях и способ оплаты. Реальные списания отключены.", out log);
        var amount = Number(panel, 1200, 1000000);
        var list = Choose(panel);
        foreach (Type type in typeof(Form1).Assembly.GetTypes())
        {
            if (!type.IsAbstract && type.IsSubclassOf(typeof(Strategy.PaymentStrategy)))
                list.Items.Add(Activator.CreateInstance(type));
        }
        list.SelectedIndex = 0;
        var order = new Strategy.Order();
        Add(panel, "Оплатить", async delegate {
            order.Payment = (Strategy.PaymentStrategy)list.SelectedItem;
            decimal sum = amount.Value;
            panel.Enabled = false;
            log.Text = "Обработка заказа…";
            try { log.Text = await Task.Run(() => order.Pay(sum)); }
            catch (Exception) { log.Text = "Ошибка оплаты. Проверьте подключение и настройки тестового API."; }
            finally { panel.Enabled = true; }
        });
    }

    void Notifications()
    {
        TextBox log;
        var panel = Page("Observer", "Подпишите получателей и измените статус. Снимите флажок для отписки.", out log);
        var order = new Observer.Order();
        string[] names = { "Клиент", "Менеджер", "Аналитика" };
        Observer.IObserver[] subscribers = { new Observer.ClientNotification(),
            new Observer.ManagerNotification(), new Observer.AnalyticsSystem() };
        for (int i = 0; i < names.Length; i++)
        {
            var item = subscribers[i];
            var box = Check(panel, names[i]);
            box.CheckedChanged += delegate {
                if (box.Checked) order.AddObserver(item);
                else order.RemoveObserver(item);
            };
            box.Checked = true;
        }
        var status = Choose(panel, "Оформлен", "В обработке", "Проверен", "Отправлен", "Доставлен");
        Add(panel, "Изменить статус", delegate { log.AppendText(order.Change(status.Text) + "\r\n"); });
    }

    void Lift()
    {
        TextBox log;
        var panel = Page("Command", "Лифт • Этажи 1–5. Перед поездкой закройте двери.", out log);
        var control = new LiftControl();
        var lift = Elevator.Instance;
        Action<string> show = delegate(string message) {
            log.Text = "Этаж " + lift.CurrentFloor + (lift.DoorsOpen ? " • Двери открыты" : " • Двери закрыты") +
                "\r\n" + message + "\r\n\r\nИстория команд\r\n";
            for (int i = 0; i < control.History.Count; i++)
                log.AppendText((i + 1) + ". " + control.History.GetCommand(i).GetType().Name + "\r\n");
        };
        Add(panel, "Вверх", delegate { show(control.Run(new MoveUpCommand())); });
        Add(panel, "Вниз", delegate { show(control.Run(new MoveDownCommand())); });
        Add(panel, "Открыть", delegate { show(control.Run(new OpenDoorCommand())); });
        Add(panel, "Закрыть", delegate { show(control.Run(new CloseDoorCommand())); });
        Add(panel, "Отменить", delegate { show(control.Undo()); });
        Add(panel, "Очистить историю", delegate { control.History.ClearHistory(); show("История очищена."); });
        show("Лифт готов.");
    }

    void Checkout()
    {
        TextBox log;
        var panel = Page("Template Method", "Оформление заказа. Сравните этапы для трёх вариантов.", out log);
        var product = Choose(panel, "Чай", "Кофе", "Сахар");
        var mode = Choose(panel, "Стандартный", "Экспресс", "С предоплатой");
        var order = new Template.Order();
        Template.OrderProcessing[] modes = { new Template.StandardOrderProcessing(),
            new Template.ExpressOrderProcessing(), new Template.PrepaidOrderProcessing() };
        Add(panel, "Оформить", delegate { log.Text = order.Process(modes[mode.SelectedIndex], product.Text); });
    }

    void Products()
    {
        TextBox log;
        var panel = Page("Iterator", "Каталог. Выберите порядок, категорию и количество товаров за один шаг.", out log);
        var sort = Choose(panel, "По категориям", "По цене", "По популярности");
        var filter = Choose(panel, "Все категории", "Напитки", "Сладости", "Фрукты");
        var count = Number(panel, 2, 10);
        var goods = new List<Goods> {
            new Goods("Чай", "Напитки", 150, 43), new Goods("Шоколад", "Сладости", 110, 30),
            new Goods("Кофе", "Напитки", 400, 56), new Goods("Печенье", "Сладости", 90, 15)
        };
        var catalog = new Catalog();
        Action reload = delegate {
            var items = goods.FindAll(g => filter.SelectedIndex == 0 || g.Category == filter.Text);
            if (sort.SelectedIndex == 0) catalog.Current = new CategoryIterator(items);
            if (sort.SelectedIndex == 1) catalog.Current = new PriceIterator(items);
            if (sort.SelectedIndex == 2) catalog.Current = new PopularityIterator(items);
            log.Text = "Найдено товаров — " + items.Count + "\r\n";
        };
        sort.SelectedIndexChanged += delegate { reload(); };
        filter.SelectedIndexChanged += delegate { reload(); };
        Add(panel, "Далее", delegate { log.AppendText(catalog.Read((int)count.Value) + "\r\n"); });
        Add(panel, "Сначала", delegate { catalog.Current.Reset(); log.Clear(); });
        reload();
    }

    void Status()
    {
        TextBox log;
        var panel = Page("State", "Смена состояния заказа. Отмена доступна до отправки.", out log);
        var order = new State.Order();
        log.Text = order.GetStatus();
        Action<bool> change = delegate(bool cancel) {
            string before = order.GetStatus();
            if (cancel) order.Cancel();
            else order.ProcessOrder();
            if (before == order.GetStatus()) log.AppendText("\r\nПереход запрещён. Статус — " + before);
            else log.AppendText("\r\n→ " + order.GetStatus());
        };
        Add(panel, "Следующий этап", delegate { change(false); });
        Add(panel, "Отменить заказ", delegate { change(true); });
        Add(panel, "Создать другой заказ", delegate { order = new State.Order(); log.Text = order.GetStatus(); });
    }

    void Cart()
    {
        TextBox log;
        var panel = Page("Memento", "Корзина. Перед каждым изменением сохраняется копия списка.", out log);
        var item = Choose(panel, "Чай", "Кофе", "Сахар");
        var cart = new ShoppingCart();
        var history = new Caretaker();
        log.Text = cart.ToString();
        Add(panel, "Добавить", delegate {
            history.Save(cart.Save());
            cart.Add(item.Text);
            log.Text = cart.ToString();
        });
        Add(panel, "Удалить", delegate {
            var before = cart.Save();
            if (cart.Remove(item.Text)) history.Save(before);
            else { log.Text = cart + "\r\nТовар отсутствует."; return; }
            log.Text = cart.ToString();
        });
        Add(panel, "Отменить изменение", delegate {
            if (history.Undo(cart)) log.Text = cart.ToString();
            else log.Text = cart + "\r\nИстория пуста.";
        });
    }

    void Costs()
    {
        TextBox log;
        var panel = Page("Visitor", "В коробке чай за 150 руб. и маленькая коробка с кофе за 400 руб. Учебная ставка налога 10%.", out log);
        var discount = Check(panel, "Скидка 10%");
        var small = new Box();
        small.Items.Add(new Product("Кофе", 400));
        var box = new Box();
        box.Items.Add(new Product("Чай", 150));
        box.Items.Add(small);
        Add(panel, "Рассчитать", delegate {
            var delivery = new DeliveryCostCalculator();
            var tax = new TaxCalculator();
            var sale = new Discount { Percent = discount.Checked ? 10 : 0 };
            sale.Accept(tax);
            new Tax { Percent = 10 }.Accept(tax);
            box.Accept(delivery);
            box.Accept(tax);
            decimal price = box.Price() * (1 - sale.Percent / 100);
            log.Text = "Товары с учётом скидки — " + price + " руб.\r\nДоставка — " + delivery.Total +
                " руб.\r\nНалог — " + tax.Total + " руб.\r\nИтого — " + (price + delivery.Total + tax.Total) + " руб.";
        });
    }

    void Messages()
    {
        TextBox log;
        var panel = Page("Mediator", "Клиент и склад пишут менеджеру. Менеджер отправляет сообщение обоим.", out log);
        var mediator = new OrderMediator();
        Component[] senders = { mediator.Buyer, mediator.Employee, mediator.Store };
        var from = Choose(panel, "Клиент", "Менеджер", "Склад");
        var message = new TextBox();
        message.Width = 340;
        message.MaxLength = 120;
        message.Text = "Когда отправят заказ?";
        panel.Controls.Add(message);
        Add(panel, "Отправить", delegate {
            log.AppendText(senders[from.SelectedIndex].Send(message.Text) + "\r\n");
        });
    }

    void Returns()
    {
        TextBox log;
        var panel = Page("Chain of Responsibility", "Возврат товара. Введите сумму в рублях. Лимиты сотрудников — 1 000, 5 000 и 20 000 руб.", out log);
        var amount = Number(panel, 6000, 1000000);
        var manager = new ManagerHandler();
        manager.Next = new SupervisorHandler();
        manager.Next.Next = new SupportHandler();
        Add(panel, "Рассмотреть возврат", delegate { log.Text = manager.HandleRequest((int)amount.Value); });
    }
}
