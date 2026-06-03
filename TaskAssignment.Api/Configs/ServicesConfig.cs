using TaskAssignment.InMemory.Db;


namespace TaskAssignment.Api.Configs
{
    public static class ServicesConfig
    {
        public static IServiceCollection AddServicesConfig(this IServiceCollection services)
        {
            // Add other service configurations here
            services.AddInMemoryDb();
            return services;
        }
    }
}
