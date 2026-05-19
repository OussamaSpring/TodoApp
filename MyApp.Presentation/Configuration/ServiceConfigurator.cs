using Microsoft.Extensions.DependencyInjection;
using MyApp.Core.Interfaces.Repositories;
using MyApp.Presentation.Views.Forms;
using MyApp.UseCases.TodoItems.Interfaces;
using MyApp.UseCases.TodoItems.Services;
using TodoApp.Data.Repositories;

namespace TodoApp.Presentation.Configuration
{
    public static class ServiceConfigurator
    {
        public static ServiceProvider Configure()
        {
            var services = new ServiceCollection();

            services.AddSingleton<ITodoRepository, TodoRepository>();

            services.AddSingleton<ITodoService, TodoService>();

            services.AddTransient<TodoForm>();

            return services.BuildServiceProvider();
        }
    }
}