using InnManager.Billing;
using InnManager.Hotels;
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
    /// Interaction logic for AddInvoiceWindow.xaml
    /// </summary>
    public partial class AddInvoiceWindow : Window
    {
        public AddInvoiceWindow()
        {
            InitializeComponent();
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleReservationSelected(object? sender, RoutedEventArgs e)
        {
            if (ReservationInput.SelectedItem is InnManager.Reservations.Reservation res && 
                DataContext is Hotel hotel)
            {
                List<InnManager.Guests.Guest> guestList = new List<Guests.Guest>();
                foreach(InnManager.Guests.Guest guest in hotel.Guests)
                {
                    if(string.Equals(guest.FirstName +" " +guest.LastName, res.GuestName))
                    {
                        guestList.Add(guest);
                    }
                }
                DueDateInput.SelectedDate = res.CheckOutDate;
                InvoiceDateInput.SelectedDate = res.CheckInDate;
                GuestInput.ItemsSource = guestList;
            }
        }

        public void HandleCreateInvoiceClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is Hotel hotel)
            {
                if (GuestInput.SelectedItem is Guests.Guest guest)
                {
                    if (ReservationInput.SelectedItem is Reservations.Reservation res)
                    {
                        if (InvoiceDateInput.SelectedDate is DateTime invoiceDate)
                        {
                            if (DueDateInput.SelectedDate is DateTime dueDate)
                            {
                                var invoice = new InnManager.Billing.Invoice()
                                {
                                    InvoiceNumber = "INV-" + res.ReservationNumber.Substring(4),
                                    InvoiceDate = invoiceDate,
                                    GuestName = guest.FirstName + " " + guest.LastName,
                                    RoomNumber = res.RoomNumber,
                                    DueDate = dueDate,
                                };
                                invoice.BillingRecords.Add(new Charge { Category = Enums.ChargeCategory.Room, Amount = res.TotalAmount, IsProcessed = true });
                                hotel.Invoices.Add(invoice);
                            }
                            else { OpenInvalidDataWindow("Invalid Due Date.");return; }
                        }
                        else { OpenInvalidDataWindow("Invalid Date Selected."); return; }
                    }
                    else { OpenInvalidDataWindow("Invalid Reservation Selection."); return; }
                }
                else { OpenInvalidDataWindow("Invalid Guest Selection.");return; }
            }
            else
            {
                OpenInvalidDataWindow("No Hotel Assigned.");
            }
            Close();
        }
        
        public void OpenInvalidDataWindow(string descriptionText)
        {
            var invalidDataWin = new DataInvalidWindow();
            invalidDataWin.DescriptionBlock.Text = descriptionText;
            invalidDataWin.ShowDialog();
        }


    }
}
