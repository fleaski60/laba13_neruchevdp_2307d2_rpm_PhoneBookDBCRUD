using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;
using System;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : ObservableObject
    {
        private readonly PhoneBookDbContext _dbContext;
        private readonly IDialogService _dialogService;

        private Contact? _originalContact;

        private string _editName = string.Empty;
        public string EditName { get => _editName; set => Set(ref _editName, value); }

        private string _editPhone = string.Empty;
        public string EditPhone { get => _editPhone; set => Set(ref _editPhone, value); }
        public Action<bool>? RequestClose { get; set; }

        public ICommand SaveCommand { get; }

        //внедрение ApplicationContext
        public ContactEditViewModel(PhoneBookDbContext dbContext, IDialogService dialogService)
        {
            _dbContext = dbContext;
            _dialogService = dialogService;

            SaveCommand = new RelayCommand(SaveChanges);
        }

        //подготовка данных для редактирования
        public void LoadContact(Contact contact)
        {
            _originalContact = contact;
            EditName = contact.Name;
            EditPhone = contact.Phone;
        }

        // Операция update
        private void SaveChanges()
        {
            if (_originalContact == null) return;

            var tempContact = new Contact(EditName, EditPhone);
            if (!tempContact.Validate())
            {
                _dialogService.ShowError("Некорректный формат имени или номера.");
                return;
            }

            try
            {

                _originalContact.Name = EditName;
                _originalContact.Phone = EditPhone;

                _dbContext.Contacts.Update(_originalContact);
                _dbContext.SaveChanges();

                RequestClose?.Invoke(true);
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Ошибка при обновлении: {ex.Message}");
            }
        }
    }
}