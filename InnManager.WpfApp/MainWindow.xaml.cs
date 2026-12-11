using InnManager.Hotels;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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

namespace InnManager.WpfApp
{




    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        /// <summary>
        /// A helper enum for displaying the proper control
        /// </summary>
        private enum CurrentlyDisplayed
        {
            Dashboard,
            Employees,
            Guests,
            Housekeeping,
            Invoices,
            Payments,
            Reports,
            Reservations,
            Rooms,
            Services,
            Settings
        }

        public MainWindow()
        {
            InitializeComponent();

            var hotel = new Hotel();

            hotel.Rooms.CollectionChanged += hotel.HandleRoomsCollectionChange;

            DataContext = hotel;
            PaymentsDisplay.PaymentsDataGrid.DataContext = PaymentsDisplay;

            // *******REMOVE BEFORE SUBMITTING************* //
            // Values added to help with testing
            var guest = new InnManager.Guests.Guest()
            {
                FirstName = "Brody",
                LastName = "Groom",
                Email = "groom.brody02@gmail.com",
                PhoneNumber = "6204407980",
                Address = "1817 COllege Heights rd",
                IDType = InnManager.Enums.IDType.DriverLicense,
                IDNumber = "1234567890"
            };

            var room = new InnManager.Rooms.Room()
            {
                RoomNumber = "101",
                RoomType = InnManager.Enums.RoomType.Standard,
                Floor = 1,
                NightlyRate = 100,
                Capacity = 4,
                Status = InnManager.Enums.RoomStatus.Available,
                IsClean = true,
                HasBalcony = false
            };

            var service = new Services.Service
            {
                ServiceName = "SomeService",
                Price = 25.00m,
                Description = "Some service for testing.",
                IsAvailable = true,
                Category = Enums.ServiceCategory.Miscellaneous
            };

            var reservation = new Reservations.Reservation
            {
                GuestName = "Brody Groom",
                NumberOfGuests = 1,
                RoomNumber = "101",
                CheckInDate = new DateTime(2026,12,1),
                CheckOutDate = new DateTime(2026,12,8),
                ReservationNumber = "RES-Gr-890-101",
                TotalAmount = (new DateTime(2026, 12, 8) - new DateTime(2026, 12, 1)).Days * 100,
                IsConfirmed = true
            };

            var employee = new Employees.Employee
            {
                FirstName = "Kayla",
                LastName = "Armendarez",
                Email = "undeadpeanut55@gmail.com",
                PhoneNumber = "6204401557",
                Position = Enums.EmployeePosition.Manager,
                HireDate = new DateTime(2026,12,1),
                EmployeeID = "EMP-Ar-557",
                IsActive = true
            };

            var task = new Housekeeping.HousekeepingTask
            {
                Description = "Some task for testing.",
                RoomNumber = "101",
                ScheduledDate = new DateTime(2026,12,8),
                AssignedStaff = "Kayla Armendarez",
                IsCompleted = false,
            };

            var invoice = new Billing.Invoice
            {
                InvoiceNumber = "INV-Gr-890-101",
                InvoiceDate = new DateTime(2026,12,1),
                GuestName = "Brody Groom",
                RoomNumber = "101",
                DueDate = new DateTime(2026,12,8)
            };
            invoice.BillingRecords.Add(new Billing.Charge { Category = Enums.ChargeCategory.Room, Amount = reservation.TotalAmount, IsProcessed = true, Date = new DateTime(2026, 12, 1), Description = "Charge for the test data" });

            var payment = new Billing.Payment
            {
                Amount = 200m,
                Date = new DateTime(2026,12,1),
                PaymentMethod = Enums.PaymentMethod.DebitCard,
                IsProcessed = true,
                ReferenceNumber = "PAY-Gr-890-DC",
                Description="Some payment used for testing."
            };
            invoice.BillingRecords.Add(payment);

            hotel.Payments.Add(payment);
            hotel.Invoices.Add(invoice);
            hotel.HousekeepingTasks.Add(task);
            hotel.Employees.Add(employee);
            hotel.Reservations.Add(reservation);
            hotel.Services.Add(service);
            hotel.Guests.Add(guest);
            hotel.Rooms.Add(room);


            //*******************************************//
        }

        /// <summary>
        /// Helper value for dealing with the display
        /// </summary>
        private CurrentlyDisplayed Display = CurrentlyDisplayed.Dashboard;

        /// <summary>
        /// Handles the switching display to the dashboard menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToDashboard(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            DashboardDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Dashboard;
        }

        /// <summary>
        /// Handles the switching display to the employees menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToEmployees(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            EmployeesDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Employees;
        }

        /// <summary>
        /// Handles the switching display to the guests menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToGuests(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            GuestsDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Guests;
        }

        /// <summary>
        /// Handles the switching display to the housekeeping menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToHousekeeping(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            HousekeepingDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Housekeeping;
        }

        /// <summary>
        /// Handles the switching display to the invoices menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToInvoices(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            InvoicesDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Invoices;
        }

        /// <summary>
        /// Handles the switching display to the payments menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToPayments(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            PaymentsDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Payments;
        }

        /// <summary>
        /// Handles the switching display to the reports menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToReports(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            ReportsDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Reports;
        }

        /// <summary>
        /// Handles the switching display to the reservations menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToReservations(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            ReservationsDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Reservations;
        }

        /// <summary>
        /// Handles the switching display to the rooms menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToRooms(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            RoomsDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Rooms;
        }

        /// <summary>
        /// Handles the switching display to the services menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToServices(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: break;
                case CurrentlyDisplayed.Settings: SettingsDisplay.Visibility = Visibility.Hidden; break;
            }
            ServicesDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Services;
        }

        /// <summary>
        /// Handles the switching display to the settings menu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void HandleSwitchToSettings(object sender, RoutedEventArgs e)
        {
            switch (Display)
            {
                case CurrentlyDisplayed.Dashboard: DashboardDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Employees: EmployeesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Guests: GuestsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Housekeeping: HousekeepingDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Invoices: InvoicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Payments: PaymentsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reports: ReportsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Reservations: ReservationsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Rooms: RoomsDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Services: ServicesDisplay.Visibility = Visibility.Hidden; break;
                case CurrentlyDisplayed.Settings: break;
            }
            SettingsDisplay.Visibility = Visibility.Visible;
            Display = CurrentlyDisplayed.Settings;
        }
    }
}