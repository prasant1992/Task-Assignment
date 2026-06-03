using Microsoft.Extensions.DependencyInjection;
using TaskAssignment.Application.Interfaces;
using TaskAssignment.InMemory.Db.Repository;

namespace TaskAssignment.InMemory.Db
{
    public static class InMemoryDbExtensions
    {
        public static IServiceCollection AddInMemoryDb(this IServiceCollection services)
        {
            services.AddSingleton<ITaskItemRepository,TaskItemRepository>();

            return services;
        }
    }
}
