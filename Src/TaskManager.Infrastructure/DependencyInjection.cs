using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Infrastructure.Data.Context;

namespace TaskManager.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddTaskInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDatabase(configuration);
            services.AddAppServices(configuration);
            services.AddAppRepositories(configuration);
            services.AddHealthCheckServices(configuration);

            return services;
        }

        private static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DbContext")));

            return services;
        }

        private static IServiceCollection AddAppServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<Core.Interfaces.Services.IProjectService, Services.ProjectService>();
            services.AddScoped<Core.Interfaces.Services.ITaskItemService, Services.TaskItemService>();
            return services;
        }

        private static IServiceCollection AddAppRepositories(
           this IServiceCollection services,
           IConfiguration configuration)
        {
            services.AddScoped(typeof(Core.Interfaces.Repos.BaseRepo.IGenericRepository<>), typeof(Repositories.BaseImplement.GenericRepository<>));
            services.AddScoped<Core.Interfaces.Repos.IProjectRepository, Repositories.ProjectRepository>();
            services.AddScoped<Core.Interfaces.Repos.ITaskItemRepository, Repositories.TaskItemRepository>();
            return services;
        }

        private static IServiceCollection AddHealthCheckServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            return services;
        }
    }
}
