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
    /// Interaction logic for HousekeepingControl.xaml
    /// </summary>
    public partial class HousekeepingControl : UserControl
    {
        public event EventHandler? OpenEdit;

        public HousekeepingControl()
        {
     
            InitializeComponent();

            OpenEdit += EditControl.HandleOpenEdit;

            EditControl.BackRequested += HandleBackRequested;
            EditControl.SaveRequested += HandleBackRequested;

            IsVisibleChanged += HandleControlChange;
        }

        public void HandleEditClick(object sender, RoutedEventArgs e)
        {
            if(HousekeepingDataGrid.SelectedItem is Housekeeping.HousekeepingTask task)
            {
                EditControl.DataContext = task;
                EditControl.Visibility = Visibility.Visible;
                HousekeepingPanel.Visibility = Visibility.Hidden;

                OpenEdit?.Invoke(this, EventArgs.Empty);
            }
        }

        public void HandleBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.HousekeepingEditControl editCtrl)
            {
                editCtrl.Visibility = Visibility.Hidden;
                HousekeepingPanel.Visibility= Visibility.Visible;
            }
        }

        public void HandleControlChange(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(EditControl.Visibility == Visibility.Visible && e.NewValue is bool isVis && isVis)
            {
                EditControl.Visibility= Visibility.Hidden;
                HousekeepingPanel.Visibility = Visibility.Visible;
                EditControl.ReassignValues();
            }
        }

        public void HandleNewTaskClick(object? sender, RoutedEventArgs e)
        {
            var taskWin = new AddHousekeepingWindow();
            taskWin.DataContext = DataContext;
            taskWin.ShowDialog();
        }
    }
}
