using System;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;

public class ReportService : MarshalByRefObject
{
    public string ReadReport() { return "Отчёт за день. Продано 12 товаров."; }
}

// RealProxy перехватывает вызов до обращения к сервису.
public class ReportProxy : RealProxy
{
    private ReportService service = new ReportService();
    private bool isAdmin;

    public ReportProxy(bool isAdmin) : base(typeof(ReportService))
    {
        this.isAdmin = isAdmin;
    }

    public override IMessage Invoke(IMessage message)
    {
        IMethodCallMessage call = (IMethodCallMessage)message;
        if (!isAdmin)
            return new ReturnMessage(new UnauthorizedAccessException("Отчёт доступен только администратору."), call);

        object result = call.MethodBase.Invoke(service, call.Args);
        return new ReturnMessage(result, null, 0, call.LogicalCallContext, call);
    }
}
