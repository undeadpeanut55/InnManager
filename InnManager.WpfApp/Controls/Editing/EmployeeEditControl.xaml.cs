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
        }

        private string _id = "";
        private string _first = "";
        private string _last = "";
        private string _email = "";
        private string _phone = "";
        private Enums.EmployeePosition _position = 0;
        private DateTime _date = DateTime.Now;
        private bool _active = false;


        public void HandleSaveClick(object sender, RoutedEventArgs e)
        {
            //data validate & make diw method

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
            }
        }

        public void InitializeValues(Employees.Employee e)
        {
            //init vals
        }

        public void ReassignValues()
        {
            //reass vals
        }
    }
}
