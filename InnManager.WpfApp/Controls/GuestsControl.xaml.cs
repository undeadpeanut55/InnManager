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
