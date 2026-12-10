using Microsoft.Extensions.DependencyInjection;

namespace Tests.Common;

public static class TestExtensions
{
    public static void RemoveServiceByType(this IServiceCollection services, Type serviceType)
    {
        var descriptor = services.FirstOrDefault(d => d.ServiceType == serviceType);

        if (descriptor != null)
        {
            services.Remove(descriptor);
        }
    }
}