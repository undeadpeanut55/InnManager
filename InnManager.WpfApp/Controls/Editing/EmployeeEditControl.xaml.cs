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
    /// Interaction logic for EmployeeEditControl.xaml
    /// </summary>
    public partial class EmployeeEditControl : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler? SaveRequested;


        public EmployeeEditControl()
        {
            InitializeComponent();

            StatusInput.ItemsSource = new string[] { "Active", "Inactive" };
        }

        private string _first = "";
        private string _last = "";
        private string _email = "";
        private string _phone = "";
        private Enums.EmployeePosition _position = 0;
        private DateTime _date = DateTime.Now;
        private bool _active = false;


        public void HandleSaveClick(object sender, RoutedEventArgs e)
        {
            if (FirstNameInput.Text.IsWhiteSpace()) { OpenDataInvalidWindow("First Name is Invalid"); return; }
            if (LastNameInput.Text.IsWhiteSpace()) { OpenDataInvalidWindow("Last Name is Invalid"); return; }
            if (EmailInput.Text.IsWhiteSpace()) { OpenDataInvalidWindow("Email is Invalid"); return; }
            if (PhoneInput.Text.IsWhiteSpace()) { OpenDataInvalidWindow("Phone Number is Invalid"); return; }
            if(DataContext is Employees.Employee emp)
            {
                if (StatusInput.SelectedItem.ToString() == "Active") { emp.IsActive = true; }
                else { emp.IsActive = false; }
            }


            SaveRequested?.Invoke(this, EventArgs.Empty);

        }

        public void HandleBackClick(object sender, RoutedEventArgs e)
        {
            ReassignValues();

            BackRequested?.Invoke(this, EventArgs.Empty);

        }

        public void HandleEditRequested(object? sender, EventArgs e)
        {
            if (DataContext is Employees.Employee employee)
            {
                InitializeValues(employee);
                if (_active) { StatusInput.SelectedItem = "Active"; }
                else { StatusInput.SelectedItem = "Inactive"; }
            }
            else { OpenDataInvalidWindow("Employee Selection is Invalid"); BackRequested?.Invoke(this, EventArgs.Empty); }
        }

        private void OpenDataInvalidWindow(string text)
        {
            var diw = new Windows.DataInvalidWindow();
            diw.DescriptionBlock.Text = text;
            diw.ShowDialog();
        }

        public void InitializeValues(Employees.Employee e)
        {
            _first = e.FirstName;
            _last = e.LastName;
            _email = e.Email;
            _phone = e.PhoneNumber;
            _active = e.IsActive;
            _date = e.HireDate;
            _position = e.Position;
        }

        public void ReassignValues()
        {
            if (DataContext is Employees.Employee e)
            {
                e.FirstName = _first;
                e.LastName = _last;
                e.Email = _email;
                e.PhoneNumber = _phone;
                e.IsActive = _active;
                e.HireDate = _date;
                e.Position = _position;
            }
        }
    }
}
