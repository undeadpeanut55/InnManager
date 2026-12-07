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
        }


        

        public void HandleNewPaymentClick(object sender, RoutedEventArgs e)
        {
            var win = new AddPaymentWindow();
            win.DataContext = this;
            win.ShowDialog();
        }

        public ObservableCollection<PaymentsWithInvoice> WithInvoices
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

        public struct PaymentsWithInvoice
        {
            public PaymentsWithInvoice(Billing.Payment payment, Billing.Invoice invoice)
            {
                Payment = payment;
                Invoice = invoice;
            }

            public Billing.Payment Payment { get; set; }
            public Billing.Invoice Invoice { get; set; }
        }

        public ObservableCollection<PaymentsWithInvoice> InitializeWithInvoices()
        {
            ObservableCollection<PaymentsWithInvoice> result = new ObservableCollection<PaymentsWithInvoice>();
            if(DataContext is Hotels.Hotel hotel)
            {
                foreach(Billing.Invoice invoice in hotel.Invoices)
                {
                    foreach(Billing.BillingRecord record in invoice.BillingRecords)
                    {
                        if(record is Billing.Payment)
                        {
                            result.Add(new PaymentsWithInvoice((Billing.Payment)record, invoice));
                        }
                    }
                }
            }
            return result;
        }

    }
}
