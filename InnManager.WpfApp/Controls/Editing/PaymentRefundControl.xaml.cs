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
    /// Interaction logic for PaymentRefundControl.xaml
    /// </summary>
    public partial class PaymentRefundControl : UserControl
    {
        public event EventHandler? BackRequested;
        public event EventHandler? ConfirmRequested;

        public PaymentRefundControl()
        {
            InitializeComponent();
        }

        public void HandleBackClick(object sender, RoutedEventArgs e)
        {


            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        public void HandleConfirmClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is PaymentsControls.PaymentWithInvoice piw)
            {
                if (piw.Payment.IsProcessed)
                {
                    piw.Payment.IsProcessed = false;
                    ConfirmRequested?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    OpenDataInvalidWindow("Payment is Already Refunded");
                }

            }

        }

        private void OpenDataInvalidWindow(string text)
        {
            var diw = new Windows.DataInvalidWindow();
            diw.DescriptionBlock.Text = text;
            diw.ShowDialog();
        }
    }
}
