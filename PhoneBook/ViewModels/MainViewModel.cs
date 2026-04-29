using PhoneBook.Core;
using PhoneBook.Models;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Contact> Contacts { get; }
        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();


            AddCommand = new RelayCommand(AddContact, CanAddContact);

            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            var newContact = new Contact(Name, Phone);
            Contacts.Add(newContact);

            Name = string.Empty;
            Phone = string.Empty;
        }

        private bool CanAddContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            if (Phone.Any(char.IsLetter)) return false;

            string digitsOnly = new string(Phone.Where(char.IsDigit).ToArray());

            return digitsOnly.Length >= 10 && digitsOnly.Length <= 12;
        }

        private void DeleteContact(Contact? contact)
        {
            if (contact != null)
            {
                Contacts.Remove(contact);
            }
        }

        private bool CanDeleteContact(Contact? contact)
        {
            return contact != null;
        }
    }
}