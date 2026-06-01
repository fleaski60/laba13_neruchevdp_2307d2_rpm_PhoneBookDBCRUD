using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly PhoneBookDbContext _dbContext;

        public ObservableCollection<Contact> Contacts { get; private set; }

        private string _name = string.Empty;
        public string Name { get => _name; set => Set(ref _name, value); }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set => Set(ref _phone, value); }

        private Contact? _selectedContact;
        public Contact? SelectedContact { get => _selectedContact; set => Set(ref _selectedContact, value); }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }

        public ContactsListViewModel(IDialogService dialogService, PhoneBookDbContext dbContext)
        {
            _dialogService = dialogService;
            _dbContext = dbContext;

            LoadData(); 

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<object>(DeleteContact, CanModifyContact);
            EditCommand = new RelayCommand<object>(EditContact, CanModifyContact);
        }

        // Операция read 
        private void LoadData()
        {
            var dbContacts = _dbContext.Contacts.ToList();
            Contacts = new ObservableCollection<Contact>(dbContacts);
            OnPropertyChanged(nameof(Contacts));
        }

        // Операция create 
        private void AddContact()
        {
            var newContact = new Contact(Name, Phone);
            if (!newContact.Validate())
            {
                _dialogService.ShowError("Некорректный формат данных.");
                return;
            }

            try
            {
                _dbContext.Contacts.Add(newContact);
                _dbContext.SaveChanges();
                Contacts.Add(newContact);

                Name = string.Empty; Phone = string.Empty;
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowError($"Ошибка БД: {ex.Message}");
            }
        }

        // Операция update
        private void EditContact(object? parameter)
        {
            if (parameter is Contact contactToEdit)
            {
                bool isSaved = _dialogService.ShowEditDialog(contactToEdit);
                if (isSaved)
                {
                    // oбновляем список
                    LoadData();
                }
            }
        }

        // Операция delete
        private void DeleteContact(object? parameter)
        {
            if (parameter is Contact contactToRemove)
            {
                if (_dialogService.ShowConfirmation($"Удалить {contactToRemove.Name}?"))
                {
                    _dbContext.Contacts.Remove(contactToRemove);
                    _dbContext.SaveChanges();
                    Contacts.Remove(contactToRemove);
                }
            }
        }

        private bool CanAddContact() => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        private bool CanModifyContact(object? parameter) => parameter is Contact;
    }
}
