using System;
using System.Net;
using System.Collections.Specialized;
using System.Runtime.Serialization.Json;
using System.IO;

namespace Strategy
{
    public abstract class PaymentStrategy
    {
        public abstract string ProcessPayment(decimal amount);
        public abstract override string ToString();
    }

    public class Card : PaymentStrategy
    {
        public override string ToString() { return "Кредитная карта"; }
        public override string ProcessPayment(decimal amount) { return "Демо. Оплата картой на " + amount + " руб."; }
    }

    public class PayPal : PaymentStrategy
    {
        public override string ToString() { return "PayPal"; }
        public override string ProcessPayment(decimal amount) { return "Демо. Счёт PayPal на " + amount + " руб."; }
    }

    public class Cash : PaymentStrategy
    {
        public override string ToString() { return "Наличные при получении"; }
        public override string ProcessPayment(decimal amount) { return "Передайте курьеру " + amount + " руб."; }
    }

    public class Transfer : PaymentStrategy
    {
        public override string ToString() { return "Перевод при получении"; }
        public override string ProcessPayment(decimal amount) { return "При получении переведите " + amount + " руб."; }
    }

    public class BankReply
    {
        public string formUrl { get; set; }
        public string errorCode { get; set; }
    }

    public class Sber : PaymentStrategy
    {
        public override string ToString() { return "Сбербанк Онлайн"; }

        public override string ProcessPayment(decimal amount)
        {
            string token = Environment.GetEnvironmentVariable("LAB3_SBER_TEST_TOKEN");
            if (string.IsNullOrWhiteSpace(token))
                return "Демо. Счёт Сбера на " + amount + " руб. Запрос не отправлен.";

            // Тестовый эквайринг. Регистрация заказа ещё не означает оплату.
            NameValueCollection fields = new NameValueCollection();
            fields["token"] = token;
            fields["orderNumber"] = Guid.NewGuid().ToString("N");
            fields["amount"] = decimal.ToInt32(amount * 100).ToString();
            fields["returnUrl"] = "https://example.com/";
            using (WebClient client = new WebClient())
            {
                byte[] data = client.UploadValues("https://3dsec.sberbank.ru/payment/rest/register.do", fields);
                var json = new DataContractJsonSerializer(typeof(BankReply));
                BankReply reply = (BankReply)json.ReadObject(new MemoryStream(data));
                if (string.IsNullOrEmpty(reply.formUrl))
                    return "Банк не зарегистрировал заказ. Код " + reply.errorCode;
                return "Тестовая форма оплаты (оплата не подтверждена)\r\n" + reply.formUrl;
            }
        }
    }

    public class Order
    {
        public PaymentStrategy Payment;
        public string Pay(decimal amount) { return Payment.ProcessPayment(amount); }
    }
}
