namespace Template
{
    public abstract class OrderProcessing
    {
        public string ProcessOrder(string product)
        {
            return "1. Выбран товар — " + product + "\r\n2. Заказ оформлен\r\n3. " +
                Payment() + "\r\n4. " + Delivery();
        }

        protected virtual string Payment() { return "Оплата при получении"; }
        protected abstract string Delivery();
    }

    public class StandardOrderProcessing : OrderProcessing
    {
        protected override string Delivery() { return "Обычная доставка за 5 дней"; }
    }

    public class ExpressOrderProcessing : OrderProcessing
    {
        protected override string Delivery() { return "Экспресс-доставка за 1 день"; }
    }

    public class PrepaidOrderProcessing : StandardOrderProcessing
    {
        protected override string Payment() { return "Внесена полная предоплата (демо)"; }
    }

    public class Order
    {
        public string Process(OrderProcessing mode, string product)
        {
            return mode.ProcessOrder(product);
        }
    }
}
