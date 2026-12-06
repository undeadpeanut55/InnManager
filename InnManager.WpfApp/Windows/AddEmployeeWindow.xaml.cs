using InnManager.Hotels;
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
    /// Interaction logic for AddEmployeeWindow.xaml
    /// </summary>
    public partial class AddEmployeeWindow : Window
    {
        public AddEmployeeWindow()
        {
            InitializeComponent();
            StatusInput.ItemsSource = new List<string> { "Active", "Inactive" };
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddEmployeeClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is Hotel hotel)
            {

                if (PositionInput.SelectedItem is Enums.EmployeePosition position)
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

                    if (EmailInput.Text.IsWhiteSpace())
                    {
                        OpenInvalidDataWindow("Invalid Email.");
                        return;
                    }

                    if (PhoneInput.Text.IsWhiteSpace())
                    {
                        OpenInvalidDataWindow("Invalid Phone Number.");
                        return;
                    }

                    if (HireDateInput.SelectedDate is DateTime hireDate)
                    {


                        var employee = new Employees.Employee
                        {
                            FirstName = FirstNameInput.Text,
                            LastName = LastNameInput.Text,
                            Email = EmailInput.Text,
                            PhoneNumber = PhoneInput.Text,
                            Position = position,
                            HireDate = hireDate,
                            EmployeeID = FirstNameInput.Text + " - " + LastNameInput.Text
                        };

                        if (string.Equals((string)StatusInput.SelectedItem, "Active"))
                        {
                            employee.IsActive = true;
                        }
                        else { employee.IsActive = false; }

                        hotel.Employees.Add(employee);

                    }
                    else { OpenInvalidDataWindow("Invalid Hire Date Selected."); return; }
                }
                else { OpenInvalidDataWindow("Invalid Position Selected."); return; }
            }
            else { OpenInvalidDataWindow("No Hotel Assigned."); }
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
