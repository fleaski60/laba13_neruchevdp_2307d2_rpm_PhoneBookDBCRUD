using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Services;
using PhoneBook.ViewModels;

namespace PhoneBook
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // РЕГИСТРАЦИЯ КОНТЕКСТА БАЗЫ ДАННЫХ
            services.AddDbContext<PhoneBookDbContext>();

            // РЕГИСТРАЦИЯ СЕРВИСОВ
            services.AddSingleton<IDialogService, DialogService>();

            // РЕГИСТРАЦИЯ VIEW MODEL
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<ContactEditViewModel>();

            services.AddTransient<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Получаем главное окно с внедренной ContactsListViewModel
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
