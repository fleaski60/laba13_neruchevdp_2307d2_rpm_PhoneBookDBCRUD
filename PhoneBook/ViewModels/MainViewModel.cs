using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

using System.Text.RegularExpressions;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly PhoneBookDbContext _dbContext;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name { get => _name; set => Set(ref _name, value); }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set => Set(ref _phone, value); }

        private Contact? _selectedContact;
        public Contact? SelectedContact { get => _selectedContact; set => Set(ref _selectedContact, value); }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel(IDialogService dialogService, PhoneBookDbContext dbContext)
        {
            _dialogService = dialogService;
            _dbContext = dbContext;

            // загрузка контактов на старте
            var dbContacts = _dbContext.Contacts.ToList();
            Contacts = new ObservableCollection<Contact>(dbContacts);

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<object>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            if (_dbContext.Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning($"Контакт с номером {Phone} уже существует в базе данных.");
                return;
            }

            try
            {
                var newContact = new Contact(Name, Phone);

                _dbContext.Contacts.Add(newContact);
                _dbContext.SaveChanges();

                Contacts.Add(newContact);

                string savedName = Name;
                Name = string.Empty;
                Phone = string.Empty;

                _dialogService.ShowInfo($"Контакт '{savedName}' успешно сохранен в базу данных!");
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError(ex.Message);
            }
        }

        private bool CanAddContact() => !string.IsNullOrWhiteSpace(Name) && new Regex(@"^(\+7\d{10}|\d+)$").IsMatch(Phone);

        private void DeleteContact(object? parameter)
        {
            if (parameter is Contact contactToRemove)
            {
                bool isConfirmed = _dialogService.ShowConfirmation($"Удалить контакт '{contactToRemove.Name}' из базы данных?");
                if (isConfirmed)
                {
                    _dbContext.Contacts.Remove(contactToRemove);
                    _dbContext.SaveChanges();
                    Contacts.Remove(contactToRemove);
                }
            }
        }

        private bool CanDeleteContact(object? parameter) => parameter is Contact;
    }
}