using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

namespace Cards625.Avalonia.DependencyInjection;
internal static class DependencyFactory
{
    private static Dictionary<Type, object> Services { get; } = new();

    public static void Register<T>(T service) where T : class
    {
        if (service == null)
            throw new ArgumentNullException(nameof(service) + " is null");

        Services.Add(typeof(T), service);
    }

    public static T Get<T>() where T : class
        => (T)Services[typeof(T)];

    public static void InjectDependencies<T>(T target) where T : class
    {
        var dependencyFields = target.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Where(x => x.IsDefined(typeof(InjectAttribute)));

        foreach (var dependencyField in dependencyFields)
        {
            Services.TryGetValue(dependencyField.FieldType, out var registeredValue);
            if (registeredValue != null)
                dependencyField.SetValue(target, registeredValue);

        }
    }
}
