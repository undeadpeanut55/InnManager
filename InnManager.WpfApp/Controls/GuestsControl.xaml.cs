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
    /// Interaction logic for GuestsControl.xaml
    /// </summary>
    public partial class GuestsControl : UserControl
    {
        public event EventHandler? OpenEditRequest;

        public GuestsControl()
        {
            InitializeComponent();

            OpenEditRequest += EditControl.HandleOpenRequest;
            EditControl.BackRequested += HandleBackRequested;
            EditControl.SaveRequested += HandleBackRequested;

            IsVisibleChanged += HandleChangeControl;

        }

        private void HandleChangeControl(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(e.NewValue is bool isVis && isVis)
            {
                if(EditControl.Visibility == Visibility.Visible)
                {
                    EditControl.ReassignValues();
                    EditControl.Visibility = Visibility.Hidden;
                    GuestsPanel.Visibility = Visibility.Visible;
                }
            }
        }

        public void HandleBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.GuestEditControl editCtrl)
            {
                editCtrl.Visibility = Visibility.Hidden;
                GuestsPanel.Visibility = Visibility.Visible;
            }
        }

        public void HandleEditClick(object sender, RoutedEventArgs e)
        {
            if(GuestsDataGrid.SelectedItem is Guests.Guest g)
            {
                EditControl.DataContext = g;
                EditControl.Visibility = Visibility.Visible;
                GuestsPanel.Visibility = Visibility.Hidden;
                OpenEditRequest?.Invoke(this, EventArgs.Empty);
            }

        }

        public void HandleAddGuestClick(object sender, RoutedEventArgs e)
        {
            var addGuestWin = new AddGuestWindow();
            addGuestWin.DataContext = DataContext;
            addGuestWin.ShowDialog();
        }


    }
}
