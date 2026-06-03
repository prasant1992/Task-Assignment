using Microsoft.Extensions.DependencyInjection;
using TaskAssignment.Application.Interfaces;

namespace TaskAssignment.InMemory.Db
{
    public static class InMemoryDbExtensions
    {
        public static IServiceCollection AddInMemoryDb(this IServiceCollection services)
        {
            services.AddSingleton<ITaskItemRepository,ITaskItemRepository>();

            return services;
        }
    }
}
