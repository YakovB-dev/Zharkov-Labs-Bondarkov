using System.Collections.Generic;

namespace Observer
{
    public interface IObserver { string Update(string status); }

    public class ClientNotification : IObserver
    {
        public string Update(string status) { return "Клиент получил статус «" + status + "»"; }
    }

    public class ManagerNotification : IObserver
    {
        public string Update(string status) { return "Менеджер видит статус «" + status + "»"; }
    }

    public class AnalyticsSystem : IObserver
    {
        private int count;
        public string Update(string status)
        {
            count++;
            return "Аналитика записала событие № " + count + " — " + status;
        }
    }

    public class Order
    {
        private List<IObserver> observers = new List<IObserver>();
        private string status = "";

        public void AddObserver(IObserver item)
        {
            if (!observers.Contains(item)) observers.Add(item);
        }

        public void RemoveObserver(IObserver item) { observers.Remove(item); }

        public string NotifyObservers()
        {
            string result = "";
            foreach (IObserver item in observers)
                result += item.Update(status) + "\r\n";
            return result;
        }

        public string Change(string value)
        {
            if (status == value) return "Статус остался прежним.";
            status = value;
            return "Статус заказа — " + status + "\r\n" + NotifyObservers();
        }
    }
}
