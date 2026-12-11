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
    /// Interaction logic for ServicesControl.xaml
    /// </summary>
    public partial class ServicesControl : UserControl
    {
        public event EventHandler? OpenEditRequested;

        public ServicesControl()
        {
            InitializeComponent();

            OpenEditRequested += EditControl.HandleOpenEditRequested;
            EditControl.BackRequested += HandleBackRequested;
            EditControl.SaveRequested += HandleBackRequested;
            IsVisibleChanged += HandleChangeControl;
        }

        public void HandleChangeControl(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(e.NewValue is bool isVis && isVis && EditControl.Visibility == Visibility.Visible)
            {
                EditControl.ReassignValues();
                EditControl.Visibility = Visibility.Hidden;
                ServicesPanel.Visibility = Visibility.Visible;
            }
        }

        public void HandleBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.ServiceEditControl editCtrl )
            {
                editCtrl.Visibility = Visibility.Hidden;
                ServicesPanel.Visibility = Visibility.Visible;
            }
        }

        public void HandleEditClick(object sender, RoutedEventArgs e)
        {
            if(ServiceDataGrid.SelectedItem is Services.Service serv)
            {
                EditControl.DataContext = serv;
                EditControl.Visibility = Visibility.Visible;
                ServicesPanel.Visibility = Visibility.Hidden;
                OpenEditRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        public void HandleAddServiceClick(object sender, RoutedEventArgs e)
        {
            var addServWin = new AddServiceWindow();
            addServWin.DataContext = DataContext;
            addServWin.ShowDialog();
        }
    }
}
