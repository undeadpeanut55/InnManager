using InnManager.Guests;
using InnManager.Hotels;
using InnManager.Reservations;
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
using System.Windows.Shapes;

namespace InnManager.WpfApp.Windows
{
    /// <summary>
    /// Interaction logic for AddReservationWindow.xaml
    /// </summary>
    public partial class AddReservationWindow : Window
    {
        public AddReservationWindow()
        {
            InitializeComponent();
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddReservationClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is Hotel hotel)
            {
                if (GuestInput.SelectedItem is Guest guest)
                {
                    if (RoomInput.SelectedItem is Room room)
                    {
                        int numGuests;
                        if (GuestNumValidation(NumberOfGuestsInput.Text, out numGuests))
                        {
                            if (numGuests > room.Capacity)
                            {
                                OpenInvalidDataWindow("Number of Guests is Too High");
                                return;
                            }

                            if (CheckInDateInput.SelectedDate is DateTime inDate)
                            {
                                if (CheckOutDateInput.SelectedDate is DateTime outDate)
                                {
                                    if (inDate > outDate)
                                    {
                                        OpenInvalidDataWindow("Check In Date is later than Check Out Date");
                                        return;
                                    }

                                    var res = new Reservation()
                                    {
                                        GuestName = guest.FirstName + " " + guest.LastName,
                                        NumberOfGuests = numGuests,
                                        RoomNumber = room.RoomNumber,
                                        CheckInDate = inDate,
                                        CheckOutDate = outDate,
                                        ReservationNumber = "RES-" + guest.GuestID.Substring(4) + "-" + room.RoomNumber,
                                        TotalAmount = room.NightlyRate * (outDate - inDate).Days
                                    };

                                    switch (StatusInput.SelectedValue.ToString())
                                    {
                                        case "System.Windows.Controls.ComboBoxItem: Pending": break;
                                        case "System.Windows.Controls.ComboBoxItem: Confirmed": res.IsConfirmed = true; break;
                                        case "System.Windows.Controls.ComboBoxItem: Checked Out": res.IsConfirmed = true; res.IsCheckedOut = true; break;
                                        case "System.Windows.Controls.ComboBoxItem: Overdue": res.IsConfirmed = true; res.IsCheckedOut = true; break;
                                        default: break;
                                    }

                                    hotel.Reservations.Add(res);
                                    Close();
                                }
                                else
                                {
                                    OpenInvalidDataWindow("Check Out Date is Invalid");
                                    return;
                                }
                            }
                            else
                            {
                                OpenInvalidDataWindow("Check In Date is Invalid");
                                return;
                            }
                        }
                        else
                        {
                            OpenInvalidDataWindow("Number of Guests is Invalid");
                            return;
                        }
                    }
                    else
                    {
                        OpenInvalidDataWindow("No Room Selected");
                        return;
                    }
                }
                else
                {
                    OpenInvalidDataWindow("No Guest Selected");
                    return;
                }
            }
            else
            {
                OpenInvalidDataWindow("No Hotel Assigned");
            }
            Close();
        }

        public bool GuestNumValidation(string input, out int result)
        {
            if (int.TryParse(input, out result)
                && result > 0)
                return true;
            else
                return false;
        }

        public void OpenInvalidDataWindow(string descriptionText)
        {
            var invalidDataWin = new DataInvalidWindow();
            invalidDataWin.DescriptionBlock.Text = descriptionText;
            invalidDataWin.ShowDialog();
        }

        public void HandleIncrementClick(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(NumberOfGuestsInput.Text, out int guestNum) && guestNum>0)
            {
                if(guestNum < int.MaxValue)
                {
                    guestNum++;
                }
                NumberOfGuestsInput.Text = guestNum.ToString();
            }
            else
            {
                NumberOfGuestsInput.Text = "1";
            }
        }

        public void HandleDecrementClick(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(NumberOfGuestsInput.Text, out int guestNum) && guestNum > 1)
            {
                    guestNum--;
                NumberOfGuestsInput.Text = guestNum.ToString();
            }
            else
            {
                NumberOfGuestsInput.Text = "1";
            }
        }

    }
}