using System.Windows;
using PhoneBook.ViewModels;

namespace PhoneBook.View
{
    public partial class EditContactWindow : Window
    {
        public EditContactWindow()
        {
            InitializeComponent();
            DataContextChanged += (s, e) =>
            {
                if (DataContext is ContactEditViewModel vm)
                {
                    vm.RequestClose = (result) =>
                    {
                        DialogResult = result;
                        Close();
                    };
                }
            };
        }
    }
}
