using InnManager.Guests;
using InnManager.Rooms;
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
    /// Interaction logic for ReservationEditControl.xaml
    /// </summary>
    public partial class ReservationEditControl : UserControl
    {
        public event EventHandler? SaveRequested;
        public event EventHandler? BackRequested;

        private string _reservationNum = "";
        private string _guest = "";
        private string _room = "";
        private DateTime _checkIn = DateTime.Now;
        private DateTime _checkOut = DateTime.Now;
        private int _guestNum = 0;
        private string _status = "";
        private decimal _amount = 0m;


        public ReservationEditControl()
        {
            InitializeComponent();

            StatusInput.ItemsSource = new string[] {"Pending", "Confirmed", "Checked Out", "Overdue"};
        }

        public void HandleOpenEdit(object? sender,  EventArgs e)
        {

            if (SaveData())
            {
                foreach (Guests.Guest g in GuestInput.ItemsSource)
                {
                    if (g.FirstName + " " + g.LastName == _guest)
                    {
                        GuestInput.SelectedItem = g;
                        break;
                    }
                }

                foreach (Rooms.Room room in RoomInput.ItemsSource)
                {
                    if (room.RoomNumber == _room)
                    {
                        RoomInput.SelectedItem = room;
                        break;
                    }
                }

                foreach (string stat in StatusInput.ItemsSource)
                {
                    if (stat == _status)
                    {
                        StatusInput.SelectedItem = stat;
                    }
                }
            }
            else
            {
                OpenInvalidDataWindow("No Reservation Selected");
                BackRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        public void HandleSaveClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is Reservations.Reservation res)
            {
                if (GuestInput.SelectedItem is Guests.Guest g)
                {
                    if (RoomInput.SelectedItem is Rooms.Room r)
                    {
                        if(CheckInInput.SelectedDate >= CheckOutInput.SelectedDate)
                            { OpenInvalidDataWindow("Check In Date Invalid"); return; }
                        if (int.TryParse(GuestNumInput.Text, out int guestNum) && guestNum >0)
                        {
                            if (guestNum > r.Capacity) 
                                { OpenInvalidDataWindow("Number of Guests is Too High"); return; }
                            if (decimal.TryParse(AmountInput.Text, out decimal amount) && amount > 0)
                            {
                                if (StatusInput.SelectedItem.ToString() == "Overdue")
                                {
                                    if (CheckOutInput.SelectedDate is DateTime date && date.Date < DateTime.Now.Date)
                                    {
                                        res.IsCheckedOut = true;
                                        res.IsConfirmed = true;
                                    }
                                    else { OpenInvalidDataWindow("Check Out Date is Not Past Due"); return; }
                                }
                                else
                                {
                                    switch (StatusInput.SelectedItem)
                                    {
                                        case "Overdue": break;
                                        case "Pending":
                                            res.IsCheckedOut = false;
                                            res.IsConfirmed = false;
                                            break;
                                        case "Confirmed":
                                            res.IsConfirmed = true;
                                            res.IsCheckedOut = false;
                                            break;
                                        case "Checked Out":
                                            res.IsCheckedOut = true;
                                            res.IsConfirmed = true;
                                            break;
                                        default:
                                            OpenInvalidDataWindow("Status Selection Invalid");
                                            return;
                                    }
                                }
                                res.ReservationNumber = "RES-" + g.GuestID.Substring(4) + "-" + r.RoomNumber;
                                res.RoomNumber = r.RoomNumber;
                                res.GuestName = g.FirstName + " " + g.LastName;
                                SaveRequested?.Invoke(this, EventArgs.Empty);
                            }
                            else { OpenInvalidDataWindow("Total Amount Invalid"); }
                        }
                        else { OpenInvalidDataWindow("Invalid Number of Guests"); }
                    }
                    else { OpenInvalidDataWindow("Room Input Invalid"); }
                }
                else { OpenInvalidDataWindow("Guest Input Invalid"); }
            }
        }

        public void HandleBackClick(object sender, RoutedEventArgs e)
        {
            ReassignValues();

            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private bool SaveData()
        {
            if (DataContext is Reservations.Reservation r)
            {
                _reservationNum = r.ReservationNumber;
                _guest = r.GuestName;
                _room = r.RoomNumber;
                _checkIn = r.CheckInDate;
                _checkOut = r.CheckOutDate;
                _guestNum = r.NumberOfGuests;
                _status = r.Status;
                _amount = r.TotalAmount;
                return true;
            }
            return false;
        }

        private void OpenInvalidDataWindow(string text)
        {
            var diw = new Windows.DataInvalidWindow();
            diw.DescriptionBlock.Text = text;
            diw.ShowDialog();
        }

        public void ReassignValues()
        {
            if (DataContext is Reservations.Reservation res)
            {
                res.CheckInDate = _checkIn;
                res.CheckOutDate = _checkOut;
                res.TotalAmount = _amount;
                res.ReservationNumber = _reservationNum;
                res.NumberOfGuests = _guestNum;
            }
        }
    }
}
