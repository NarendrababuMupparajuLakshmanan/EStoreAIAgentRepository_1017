using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace ProductAPI.Application
{
    /// <summary>
    /// This Class is used to Create Object for the All Dependencies in 
    /// the Application Layer
    /// </summary>
    public static class Dependencies
    {
        public static IServiceCollection
           RegisterServices(this IServiceCollection services)
        {

            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });


            return services;
        }
    }
}
