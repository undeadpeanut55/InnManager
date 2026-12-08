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
    /// Interaction logic for AddPaymentWindow.xaml
    /// </summary>
    public partial class AddPaymentWindow : Window
    {
        public AddPaymentWindow()
        {
            InitializeComponent();
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddPaymentClick(object sender, RoutedEventArgs e)
        {
            if(DataContext is Controls.PaymentsControls payCtrl)
            {

            if (payCtrl.DataContext is Hotel hotel)
            {
                if (InvoiceInput.SelectedItem is InnManager.Billing.Invoice invoice)
                {
                    if (PaymentMethodInput.SelectedItem is InnManager.Enums.PaymentMethod paymentMethod)
                    {
                        if (decimal.TryParse(AmountInput.Text, out decimal amount) && amount > 0)
                        {
                            if (PaymentDateInput.SelectedDate is DateTime date)
                            {
                                var payment = new InnManager.Billing.Payment
                                {
                                    Amount = amount,
                                    Date = date,
                                    PaymentMethod = paymentMethod,
                                    IsProcessed = true
                                };

                                payment.ReferenceNumber = "PAY" + invoice.InvoiceNumber.Substring(3, 8);
                                switch (paymentMethod)
                                {
                                    case InnManager.Enums.PaymentMethod.CreditCard: payment.ReferenceNumber += "CC"; break;
                                    case InnManager.Enums.PaymentMethod.Cash: payment.ReferenceNumber += "CASH"; break;
                                    case InnManager.Enums.PaymentMethod.BankTransfer: payment.ReferenceNumber += "BANK"; break;
                                    case InnManager.Enums.PaymentMethod.DebitCard: payment.ReferenceNumber += "DC"; break;
                                    case InnManager.Enums.PaymentMethod.DigitalWallet: payment.ReferenceNumber += "DIGI"; break;
                                    default: break;
                                }
                                invoice.AddRecord(payment);
                                hotel.Payments.Add(payment);
                                    payCtrl.WithInvoices.Add(new Controls.PaymentsControls.PaymentsWithInvoice(payment, invoice));
                            }
                            else { OpenInvalidDataWindow("Invalid Date Selected"); return; }
                        }
                        else { OpenInvalidDataWindow("Invalid Amount."); return; }
                    }
                    else { OpenInvalidDataWindow("Invalid Payment Method Selected."); return; }
                }
                else { OpenInvalidDataWindow("Invalid Invoice Selection"); return; }
            }
            else { OpenInvalidDataWindow("No Hotel Assigned."); }
            Close();
            }
            else
            {
                Close();
            }

        }

        public void OpenInvalidDataWindow(string descriptionText)
        {
            var invalidDataWin = new DataInvalidWindow();
            invalidDataWin.DescriptionBlock.Text = descriptionText;
            invalidDataWin.ShowDialog();
        }

        public void HandleIncrementClick(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountInput.Text, out decimal amount) && amount > 0m)
            {
                if (amount < decimal.MaxValue)
                {
                    amount++;
                }
                string amountString = amount.ToString();
                if (amountString.Contains('.'))
                {
                    AmountInput.Text = amountString.Substring(0, amountString.IndexOf('.') + 1) + amountString.Substring(amountString.IndexOf('.') + 1, 2);
                }
                else
                {
                    AmountInput.Text = amount.ToString();
                }
            }
            else
            {
                AmountInput.Text = "1.00";
            }
        }

        public void HandleDecrementClick(object sender, RoutedEventArgs e)
        {
            if (decimal.TryParse(AmountInput.Text, out decimal amount) && amount > 1m)
            {
                amount--;
                string amountString = amount.ToString();
                if (amountString.Contains('.'))
                {
                    AmountInput.Text = amountString.Substring(0, amountString.IndexOf('.') + 1) + amountString.Substring(amountString.IndexOf('.') + 1, 2);
                }
                else
                {
                    AmountInput.Text = amount.ToString();
                }
            }
            else
            {
                AmountInput.Text = "1.00";
            }
        }

        public void HandleInvoiceSelectionChanged(object sender, RoutedEventArgs e)
        {
            if(sender is ComboBox combo)
            {
                if(combo.Name == "InvoiceInput")
                {
                    if(combo.SelectedItem is Billing.Invoice invoice)
                    {
                        GuestInput.Text = invoice.GuestName;

                    }
                }

            }
        }

    }
}
