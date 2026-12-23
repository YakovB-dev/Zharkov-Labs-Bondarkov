public abstract class DeliverySystem
{
    public abstract string Name();
    public abstract int Cost();
    public abstract int Days();
    public virtual string Track() { return "Заказ принят"; }
}

public class Courier : DeliverySystem
{
    public override string Name() { return "Курьер"; }
    public override int Cost() { return 350; }
    public override int Days() { return 4; }
}

public class Post : DeliverySystem
{
    public override string Name() { return "Почта"; }
    public override int Cost() { return 200; }
    public override int Days() { return 7; }
}

public class Pickup : DeliverySystem
{
    public override string Name() { return "Самовывоз"; }
    public override int Cost() { return 0; }
    public override int Days() { return 3; }
}

// Заглушка вместо обращения к сайту службы доставки.
public class CourierApi
{
    public int ExtraCost() { return 250; }
    public string Status() { return "Заказ передан на срочную обработку"; }
}

public class ExpressDeliverySystem : DeliverySystem
{
    private DeliverySystem delivery;
    private CourierApi api = new CourierApi();

    public ExpressDeliverySystem(DeliverySystem delivery)
    {
        this.delivery = delivery;
    }

    public override string Name() { return delivery.Name() + " (экспресс)"; }
    public override int Cost() { return delivery.Cost() + api.ExtraCost(); }
    public override int Days() { return 2; }
    public override string Track() { return api.Status(); }
}
