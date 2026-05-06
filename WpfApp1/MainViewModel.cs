using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace WpfApp1
{
    public class MainViewModel : ObservableObject, IDataErrorInfo
    {
        private string _newName = string.Empty;
        private string _newPhone = string.Empty;
        private Contact _selectedContact;

        public ObservableCollection<Contact> Contacts { get; }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public string NewName
        {
            get => _newName;
            set
            {
                if (Set(ref _newName, value))
                    OnPropertyChanged(nameof(NewName));
            }
        }

        public string NewPhone
        {
            get => _newPhone;
            set
            {
                if (Set(ref _newPhone, value))
                    OnPropertyChanged(nameof(NewPhone));
            }
        }

        public Contact SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();
            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            Contacts.Add(new Contact
            {
                Name = NewName.Trim(),
                Phone = NewPhone.Trim()
            });
            NewName = string.Empty;
            NewPhone = string.Empty;
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(NewName) &&
                   !string.IsNullOrWhiteSpace(NewPhone) &&
                   string.IsNullOrEmpty(this["NewName"]) &&
                   string.IsNullOrEmpty(this["NewPhone"]);
        }

        private void DeleteContact(object parameter)
        {
            if (parameter is Contact contact)
                Contacts.Remove(contact);
        }

        private bool CanDeleteContact(object parameter)
        {
            return parameter is Contact;
        }


        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "NewName":
                        if (string.IsNullOrWhiteSpace(NewName))
                            return "Имя не может быть пустым";
                        break;
                    case "NewPhone":
                        if (string.IsNullOrWhiteSpace(NewPhone))
                            return "Телефон не может быть пустым";
                        if (!Regex.IsMatch(NewPhone.Trim(), @"^(\+7)?\d{10}$"))
                            return "Формат: +7XXXXXXXXXX или 10 цифр";
                        break;
                }
                return null;
            }
        }
    }
}
