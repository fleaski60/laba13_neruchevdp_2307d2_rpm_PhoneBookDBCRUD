
using PhoneBook.ViewModels;
using System;
using System.Text.RegularExpressions;

namespace PhoneBook.Models
{
    public partial class Contact : ObservableObject
    {
        public Contact()
        {
        }

        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;

            return new Regex(@"^(\+7\d{10}|\d+)$").IsMatch(Phone);
        }
    }
}