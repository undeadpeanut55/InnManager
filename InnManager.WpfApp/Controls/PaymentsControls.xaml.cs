using InnManager.WpfApp.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for PaymentsControls.xaml
    /// </summary>
    public partial class PaymentsControls : UserControl
    {
        public PaymentsControls()
        {
            InitializeComponent();

            IsVisibleChanged += HandleControlChange;
            RefundControl.BackRequested += HandleBackRequested;
            RefundControl.ConfirmRequested += HandleBackRequested;
        }

        public void HandleBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.PaymentRefundControl refCtrl)
            {
                refCtrl.Visibility = Visibility.Hidden;
                PaymentsPanel.Visibility = Visibility.Visible;
            }
        }

        public void HandleRefundClick(object sender, RoutedEventArgs e)
        {
            if(PaymentsDataGrid.SelectedItem is PaymentWithInvoice pwi)
            {
                RefundControl.DataContext = pwi;
                RefundControl.Visibility = Visibility.Visible;
                PaymentsPanel.Visibility = Visibility.Hidden;
            }
        }

        public void HandleControlChange(object? sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is bool isVis && isVis && RefundControl.Visibility == Visibility.Visible)
            {
                RefundControl.Visibility = Visibility.Hidden;
                PaymentsPanel.Visibility = Visibility.Visible;
            }
        }

        

        public void HandleNewPaymentClick(object sender, RoutedEventArgs e)
        {
            var win = new AddPaymentWindow
            {
                DataContext = this
            };
            win.ShowDialog();
        }

        public ObservableCollection<PaymentWithInvoice> WithInvoices
        {
            get
            {
                if (!structSet)
                {
                    field = InitializeWithInvoices();
                    if(field.Count != 0)
                    {
                        structSet = true;
                    }
                    
                }
                return field;
            }
            set;
        } = [];


        private bool structSet = false;

        public struct PaymentWithInvoice(Billing.Payment payment, Billing.Invoice invoice)
        {
            public Billing.Payment Payment { get; set; } = payment;
            public Billing.Invoice Invoice { get; set; } = invoice;
        }

        public ObservableCollection<PaymentWithInvoice> InitializeWithInvoices()
        {
            var result = new ObservableCollection<PaymentWithInvoice>();
            if(DataContext is Hotels.Hotel hotel)
            {
                foreach(Billing.Invoice invoice in hotel.Invoices)
                {
                    foreach(Billing.BillingRecord record in invoice.BillingRecords)
                    {
                        if(record is Billing.Payment payment)
                        {
                            result.Add(new PaymentWithInvoice(payment, invoice));
                        }
                    }
                }
            }
            return result;
        }

    }
}
