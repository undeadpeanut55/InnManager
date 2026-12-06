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
    /// Interaction logic for AddHousekeepingWindow.xaml
    /// </summary>
    public partial class AddHousekeepingWindow : Window
    {
        public AddHousekeepingWindow()
        {
            InitializeComponent();
            StatusInput.ItemsSource = new List<string> { "Completed", "Not Completed" };
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddTaskClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is Hotels.Hotel hotel)
            {
                if (RoomInput.SelectedItem is Rooms.Room room)
                {
                    if (EmployeeInput.SelectedItem is Employees.Employee employee)
                    {
                        if (DateInput.SelectedDate is DateTime date)
                        {
                            var task = new Housekeeping.HousekeepingTask
                            {
                                Description = DescriptionInput.Text,
                                RoomNumber = room.RoomNumber,
                                ScheduledDate = date,
                                AssignedStaff = employee.FirstName + " " + employee.LastName
                            };

                            if (StatusInput.Text.Equals("Not Completed"))
                            {
                                task.IsCompleted = false;
                            }
                            else task.IsCompleted = true;

                            hotel.HousekeepingTasks.Add(task);
                        }
                        else { OpenInvalidDataWindow("Invalid Date Selected.");return; }
                    }
                    else { OpenInvalidDataWindow("Invalid Employee Selected."); return; }
                }
                else { OpenInvalidDataWindow("Invalid Room Selected.");return; }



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
