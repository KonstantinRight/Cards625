using System;
using System.Net.Http;
using System.Collections.Generic;

namespace Cards625.Avalonia.Framework;
public static class ServiceLocator
{
    private static Dictionary<Type, object> Services { get; } = new();
    static ServiceLocator()
    {
        var handler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(10)
        };
        Services.Add(typeof(HttpClient), new HttpClient(handler));
    }

    public static T Get<T>()
        => (T)Services[typeof(T)];
}
