using Accessibility;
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

        private string _roomNum = "";
        private int _floor = 0;
        private Enums.RoomType _type = 0;
        private Enums.RoomStatus _status = 0;
        private bool _balcony = false;
        private bool _clean = false;
        private int _cap = 0;
        private decimal _rate = 0m;


        public RoomEditControl()
        {
            InitializeComponent();
        }

        public void HandleBackToRoomsClick(object sender, RoutedEventArgs e)
        {
            ReassignAllValues();

            BackRequested?.Invoke(this, EventArgs.Empty);
        }


        public void HandleOpenEditRequest(object? sender, Rooms.Room r)
        {
            _roomNum = r.RoomNumber;
            _floor = r.Floor;
            _type = r.RoomType;
            _status = r.Status;
            _balcony = r.HasBalcony;
            _clean = r.IsClean;
            _cap = r.Capacity;
            _rate = r.NightlyRate;
        }



        public void ReassignAllValues()
        {
            if (DataContext is Rooms.Room room)
            {
                room.RoomNumber = _roomNum;
                room.RoomType = _type;
                room.Floor= _floor;
                room.Capacity = _cap;
                room.IsClean = _clean;
                room.HasBalcony= _balcony;
                room.Status= _status;
                room.NightlyRate= _rate;
            }
        }

    }
}
