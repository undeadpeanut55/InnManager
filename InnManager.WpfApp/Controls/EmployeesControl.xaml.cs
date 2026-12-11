using InnManager.WpfApp.Windows;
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

namespace InnManager.WpfApp.Controls
{
    /// <summary>
    /// Interaction logic for EmployeesControl.xaml
    /// </summary>
    public partial class EmployeesControl : UserControl
    {
        public event EventHandler? EditRequested;

        public EmployeesControl()
        {
            InitializeComponent();


            EditRequested += EditControl.HandleEditRequested;
            EditControl.SaveRequested += HandleBackRequested;
            EditControl.BackRequested += HandleBackRequested;
            IsVisibleChanged += HandleControlChange;
        }

        public void HandleControlChange(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(e.NewValue is bool isVis && isVis && EditControl.Visibility == Visibility.Visible)
            {
                EditControl.Visibility = Visibility.Hidden;
                EmployeesPanel.Visibility = Visibility.Visible;

                EditControl.ReassignValues();
            }
        }

        public void HandleBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.EmployeeEditControl editCtrl)
            {
                editCtrl.Visibility = Visibility.Hidden;
                EmployeesPanel.Visibility= Visibility.Visible;
            }
        }


        public void HandleEditClick(object sender, RoutedEventArgs e)
        {
            if(EmployeesDataGrid.SelectedItem is Employees.Employee emp)
            {
                EditControl.DataContext = emp;
                EditControl.Visibility = Visibility.Visible;
                EmployeesPanel.Visibility = Visibility.Hidden;

                EditRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        public void HandleNewEmployeeClick(object? sender, RoutedEventArgs e)
        {
            var empWin = new AddEmployeeWindow { DataContext = DataContext };
            empWin.ShowDialog();
        }
    }
}
