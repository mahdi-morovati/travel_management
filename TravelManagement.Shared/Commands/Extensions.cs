using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TravelManagement.Shared.Abstractions.Commands;

namespace TravelManagement.Shared.Commands
{
    public static class Extensions
    {
        public static IServiceCollection AddCommands(this IServiceCollection services)
        {
            var assembly = Assembly.GetCallingAssembly();

            services.AddSingleton<ICommandDispatcher, InMemoryCommandDispatcher>();
            /*
                Find all the handlers that implement ICommandHandler and inject with Scoped life time
                So we dont need to register any command handler
             */
            services.Scan(s => s.FromAssemblies(assembly)
            .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());
            return services;
        }
    }
}
