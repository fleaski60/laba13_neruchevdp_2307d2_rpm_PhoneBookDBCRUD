using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.View;
using PhoneBook.ViewModels;
namespace PhoneBook.Services
{
    public class DialogService : IDialogService
    {
        public void ShowInfo(string message, string title = "Информация") => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        public void ShowWarning(string message, string title = "Внимание") => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        public void ShowError(string message, string title = "Ошибка") => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        public bool ShowConfirmation(string message, string title = "Подтверждение") => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

        // Реализация вызова окна редактирования
        public bool ShowEditDialog(Models.Contact contactToEdit)
        {
            // Получаем ViewModel редактирования из DI контейнера
            var editViewModel = App.ServiceProvider.GetRequiredService<ContactEditViewModel>();

            // Передаем ей контакт для редактирования
            editViewModel.LoadContact(contactToEdit);

            // Создаем окно и привязываем ViewModel
            var editWindow = new EditContactWindow
            {
                DataContext = editViewModel,
                Owner = Application.Current.MainWindow // Делаем окно модальным
            };

            // Возвращаем результат диалога (true, если нажали "Сохранить")
            return editWindow.ShowDialog() == true;
        }
    }
}
