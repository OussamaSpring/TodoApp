using Microsoft.Extensions.DependencyInjection;
using MyApp.Presentation.Views.Forms;
using System;
using System.Windows.Forms;
using TodoApp.Presentation.Configuration;

namespace MyApp.Presentation
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var provider = ServiceConfigurator.Configure();

            var form = provider.GetRequiredService<TodoForm>();

            Application.Run(form);
        }
    }
}
