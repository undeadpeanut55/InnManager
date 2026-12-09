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
    /// Interaction logic for RoomEditControl.xaml
    /// </summary>
    public partial class RoomEditControl : UserControl
    {

        public event EventHandler? BackRequested;

        public RoomEditControl()
        {
            InitializeComponent();
        }

        public void HandleBackToRoomsClick(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }


    }
}
