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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace InnManager.WpfApp.Controls.Editing
{
    /// <summary>
    /// Interaction logic for GuestEditControl.xaml
    /// </summary>
    public partial class GuestEditControl : UserControl
    {
        public event EventHandler? SaveRequested;
        public event EventHandler? BackRequested;

        private string _guest = "";
        private string _first = "";
        private string _last = "";
        private string _phone = "";
        private string _email = "";
        private string _address = "";
        private string _idNum = "";
        private Enums.IDType _idType = Enums.IDType.Other;
        private bool _checked = false;

        public GuestEditControl()
        {
            InitializeComponent();
        }

        public void HandleOpenRequest(object? sender, EventArgs e)
        {
            if (DataContext is Guests.Guest g)
            {
                _guest = g.GuestID;
                _first = g.FirstName;
                _last = g.LastName;
                _phone = g.PhoneNumber;
                _email = g.Email;
                _address = g.Address;
                _idNum = g.IDNumber;
                _idType = g.IDType;
                _checked = g.IsCheckedIn;
            }
        }

        public void HandleBackClick(object sender, RoutedEventArgs e)
        {
            ReassignValues();

            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        /*
                    private string _guest = "";
        private string _first = "";
        private string _last = "";
        private string _phone = "";
        private string _email = "";
        private string _address = "";
        private string _idNum = "";
        private Enums.IDType _idType = Enums.IDType.Other;
        private bool _checked = false;

        */

        public void HandleSaveClick(object sender, RoutedEventArgs e)
        {
            if(DataContext is Guests.Guest g)
            {
                if (_idNum.IsWhiteSpace())
                {
                    OpenDataInvalidWindow("ID Number is Invalid");
                    return;
                }

                if (_address.IsWhiteSpace())
                {
                    OpenDataInvalidWindow("Address in Invalid");
                    return;
                }
                if (_first.IsWhiteSpace())
                {
                    OpenDataInvalidWindow("First Name is Invalid");
                    return;
                }
                if(_last.IsWhiteSpace())
                {
                    OpenDataInvalidWindow("Last Name is Invalid");
                    return;
                }
                if (_phone.IsWhiteSpace())
                {
                    OpenDataInvalidWindow("Phone Number is Invalid");
                    return;
                }
                if (_email.IsWhiteSpace())
                {
                    OpenDataInvalidWindow("Email is Invalid");
                    return;
                }


            SaveRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        public void ReassignValues()
        {
            if(DataContext is Guests.Guest g)
            {
                g.IDNumber = _idNum;
                g.FirstName = _first;
                g.LastName = _last;
                g.PhoneNumber = _phone;
                g.Email = _email;
                g.Address = _address;
                g.IDType = _idType;
                g.IsCheckedIn = _checked;
            }

        }

        private void OpenDataInvalidWindow(string text)
        {
            var diw = new Windows.DataInvalidWindow();
            diw.DescriptionBlock.Text = text;
            diw.ShowDialog();
        }
    }
}
