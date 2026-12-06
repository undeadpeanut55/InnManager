using InnManager.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace InnManager.WpfApp.Windows
{
    /// <summary>
    /// Interaction logic for AddGuestWindow.xaml
    /// </summary>
    public partial class AddGuestWindow : Window
    {
        public AddGuestWindow()
        {
            InitializeComponent();
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddGuestClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is InnManager.Hotels.Hotel hotel)
            {
                if (FirstNameInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid First Name.");
                    return;
                }

                if (LastNameInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid Last Name.");
                    return;
                }

                if (PhoneInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid Phone Number.");
                    return;
                }

                if (AddressInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid Address.");
                    return;
                }

                if (EmailInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid Email.");
                    return;
                }

                if (IDNumberInput.Text.IsWhiteSpace())
                {
                    OpenInvalidDataWindow("Invalid ID Number.");
                    return;
                }

                var guest = new InnManager.Guests.Guest()
                {
                    FirstName = FirstNameInput.Text,
                    LastName = LastNameInput.Text,
                    PhoneNumber = PhoneInput.Text,
                    Address = AddressInput.Text,
                    Email = EmailInput.Text,
                    IDType = (IDType)IDTypeInput.SelectedItem,
                    IDNumber = IDNumberInput.Text
                };


                hotel.Guests.Add(guest);
            }
            else
            {
                OpenInvalidDataWindow("No Hotel Assigned.");
            }


            Close();
        }

        public void OpenInvalidDataWindow(string descriptionText)
        {
            var invalidDataWin = new DataInvalidWindow();
            invalidDataWin.DescriptionBlock.Text = descriptionText;
            invalidDataWin.ShowDialog();
        }

    }
}
