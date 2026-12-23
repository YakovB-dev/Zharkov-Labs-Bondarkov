public abstract class Handler
{
    public Handler Next;
    public abstract string HandleRequest(int amount);

    protected string Pass(int amount)
    {
        if (Next == null) return "Требуется ручная проверка.";
        return Next.HandleRequest(amount);
    }
}

public class ManagerHandler : Handler
{
    public override string HandleRequest(int amount)
    {
        if (amount <= 0) return "Неверная сумма.";
        if (amount <= 1000) return "Менеджер одобрил возврат.";
        return "Менеджер передал запрос.\r\n" + Pass(amount);
    }
}

public class SupervisorHandler : Handler
{
    public override string HandleRequest(int amount)
    {
        if (amount <= 5000) return "Руководитель одобрил возврат.";
        return "Руководитель передал запрос.\r\n" + Pass(amount);
    }
}

public class SupportHandler : Handler
{
    public override string HandleRequest(int amount)
    {
        if (amount <= 20000) return "Поддержка одобрила возврат.";
        return "Лимит поддержки превышен.\r\n" + Pass(amount);
    }
}
