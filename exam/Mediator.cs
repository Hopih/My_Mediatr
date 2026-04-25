namespace exam;
using System.Reflection;
public class Mediator
{
    public IResponse Send(IRequest request)
    {
        var types = Assembly.GetExecutingAssembly().GetTypes();
        foreach (var type in types)
        {
            var interfaces = type.GetInterfaces();
            foreach (var res in interfaces)
            {
                if (res.IsGenericType && res.GetGenericTypeDefinition() == typeof(IHandler<,>) && res.GetGenericArguments().Length == 2)
                {
                    var args = res.GetGenericArguments();
                    var requestType = args[0]; 
                    if (requestType == request.GetType())
                    {
                        var instance = Activator.CreateInstance(type);
                        return (IResponse)type.GetMethod("Handle").Invoke(instance, new object[] { request });
                    }
                }
            }
        }
        return null;
    }
}


