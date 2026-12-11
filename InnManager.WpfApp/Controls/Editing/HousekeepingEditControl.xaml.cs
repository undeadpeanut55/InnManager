using System;
using System.Collections.Generic;
using System.Security.Policy;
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
    /// Interaction logic for HousekeepingEditControl.xaml
    /// </summary>
    public partial class HousekeepingEditControl : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler? SaveRequested;

        private string _desc = "";
        private string _staff = "";
        private string _room = "";
        private DateTime _date = DateTime.Now;
        private bool _comp = false;



        public HousekeepingEditControl()
        {
            InitializeComponent();

            StatusInput.ItemsSource = new string[] { "Completed", "Not Completed" };
        }

        public void HandleSaveClick(object sender, RoutedEventArgs e)
        {
            if (DescriptionInput.Text.IsWhiteSpace()) { OpenDataInvalidWindow("Description is Invalid"); return; }
            if(DataContext is Housekeeping.HousekeepingTask task)
            {
                if (AssignedStaffInput.SelectedItem is Employees.Employee emp) 
                {
                    if (RoomInput.SelectedItem is Rooms.Room room) { task.RoomNumber = room.RoomNumber; task.AssignedStaff = emp.ToString(); }
                    else { OpenDataInvalidWindow("Room Number Input Error");return; }
                }
                else { OpenDataInvalidWindow("Assigned Staff Input Error"); return; }



                if (StatusInput.SelectedItem.ToString() == "Completed") { task.IsCompleted = true; }
                else { task.IsCompleted = false; }

                SaveRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        public void HandleBackClick(object sender, RoutedEventArgs e)
        {
            ReassignValues();

            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        public void HandleOpenEdit(object? sender, EventArgs e)
        {
            if(DataContext is Housekeeping.HousekeepingTask task)
            {
                InitializeValues(task);
            }
            else { BackRequested?.Invoke(this, EventArgs.Empty); }
        }

        public void InitializeValues(Housekeeping.HousekeepingTask task)
        {
            _desc = task.Description;
            _staff = task.AssignedStaff;
            _room = task.RoomNumber;
            _date = task.ScheduledDate;
            _comp = task.IsCompleted;
            if (_comp) { StatusInput.SelectedItem = "Completed"; }
            else { StatusInput.SelectedItem = "Not Completed"; }
            foreach (Employees.Employee e in AssignedStaffInput.ItemsSource)
            {
                if(e.ToString() == _staff) { AssignedStaffInput.SelectedItem = e;break; }
            }

            foreach(Rooms.Room r in RoomInput.ItemsSource)
            {
                if(r.RoomNumber == _room) {  RoomInput.SelectedItem = r;break;}
            }
        }

        public void ReassignValues()
        {
            if(DataContext is Housekeeping.HousekeepingTask task)
            {
                task.Description = _desc;
                task.AssignedStaff = _staff;
                task.RoomNumber = _room;
                task.ScheduledDate = _date;
                task.IsCompleted = _comp;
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
