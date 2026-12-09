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
    /// Interaction logic for RoomsControl.xaml
    /// </summary>
    public partial class RoomsControl : UserControl
    {
        public event EventHandler<Rooms.Room>? OpenEditRequest;
 
        public RoomsControl()
        {
            InitializeComponent();
            RoomEditControlPanel.BackRequested += HandleRoomEditBackRequested;
            this.OpenEditRequest += RoomEditControlPanel.HandleOpenEditRequest;
            RoomEditControlPanel.SaveRequested += HandleRoomEditBackRequested;
        }

        public void HandleAddRoomClick(object sender,  RoutedEventArgs e)
        {
            AddRoomWindow addRoomWin = new AddRoomWindow();
            addRoomWin.DataContext = DataContext;
            addRoomWin.ShowDialog();
        }

        public void HandleEditClick(object sender, RoutedEventArgs e)
        {
            if(RoomsDataGrid.SelectedItem is Rooms.Room room)
            {
                RoomEditControlPanel.DataContext = room;
                RoomEditControlPanel.Visibility = Visibility.Visible;
                RoomsControlPanel.Visibility = Visibility.Hidden;
                OpenEditRequest?.Invoke(this, room);
                
            }
        }

        public void HandleRoomEditBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.RoomEditControl editControl)
            {
                editControl.Visibility = Visibility.Hidden;
                RoomsControlPanel.Visibility = Visibility.Visible;
            }
        }


    }
}
