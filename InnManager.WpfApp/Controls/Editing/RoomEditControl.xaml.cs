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

        private Rooms.Room _roomData = new();

        public RoomEditControl()
        {
            InitializeComponent();
        }

        public void HandleBackToRoomsClick(object sender, RoutedEventArgs e)
        {

            //Name all the inputs then reset them back to the values in the saved _roomData

            BackRequested?.Invoke(this, EventArgs.Empty);
        }


        public void HandleOpenEditRequest(object? sender, Rooms.Room r)
        {
            _roomData = r;
        }



    }
}
