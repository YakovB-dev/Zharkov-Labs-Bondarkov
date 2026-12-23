namespace State
{
    public abstract class OrderState
    {
        public abstract string GetStatus();
        public virtual OrderState ProcessOrder() { return this; }
        public virtual OrderState Cancel() { return this; }
    }

    public class NewOrder : OrderState
    {
        public override string GetStatus() { return "Новый"; }
        public override OrderState ProcessOrder() { return new Processing(); }
        public override OrderState Cancel() { return new Cancelled(); }
    }

    public class Processing : OrderState
    {
        public override string GetStatus() { return "В обработке"; }
        public override OrderState ProcessOrder() { return new Shipped(); }
        public override OrderState Cancel() { return new Cancelled(); }
    }

    public class Shipped : OrderState
    {
        public override string GetStatus() { return "Отправлен"; }
        public override OrderState ProcessOrder() { return new Delivered(); }
    }

    public class Delivered : OrderState
    {
        public override string GetStatus() { return "Доставлен"; }
    }

    public class Cancelled : OrderState
    {
        public override string GetStatus() { return "Отменен"; }
    }

    public class Order
    {
        private OrderState state = new NewOrder();
        public string GetStatus() { return state.GetStatus(); }
        public void ProcessOrder() { state = state.ProcessOrder(); }
        public void Cancel() { state = state.Cancel(); }
    }
}
