using Microsoft.Maui.Controls;

namespace Warehouse.Maui.Infrastructure;

public sealed class ServiceRouteFactory : RouteFactory
{
    private readonly Func<IServiceProvider, Element> _factory;

    public ServiceRouteFactory(
        Func<IServiceProvider, Element> factory)
    {
        _factory = factory;
    }

    public override Element GetOrCreate()
    {
        return _factory(
            Application.Current!.Handler!.MauiContext!.Services
        );
    }

    public override Element GetOrCreate(IServiceProvider services)
    {
        return _factory(services);
    }
}