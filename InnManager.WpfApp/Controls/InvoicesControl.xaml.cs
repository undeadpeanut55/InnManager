using InnManager.WpfApp.Windows;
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
    /// Interaction logic for InvoicesControl.xaml
    /// </summary>
    public partial class InvoicesControl : UserControl
    {

        public InvoicesControl()
        {
            InitializeComponent();

            ViewControl.BackRequested += HandleBackRequested;
            IsVisibleChanged += HandleControlChange;
        }

        public void HandleControlChange(object sender, DependencyPropertyChangedEventArgs e)
        {
            if(e.NewValue is bool isVis && isVis && ViewControl.Visibility == Visibility.Visible)
            {
                ViewControl.Visibility = Visibility.Hidden;
                InvoicesPanel.Visibility = Visibility.Visible;
            }
        }

        public void HandleBackRequested(object? sender, EventArgs e)
        {
            if(sender is Editing.InvoiceViewControl invCtrl)
            {
                invCtrl.Visibility = Visibility.Hidden;
                InvoicesPanel.Visibility = Visibility.Visible;
            }
        }

        public void HandleNewInvoiceClick(object sender, RoutedEventArgs e)
        {
            var invoiceWindow = new AddInvoiceWindow();
            invoiceWindow.DataContext = DataContext;
            invoiceWindow.ShowDialog();
        }

        public void HandleViewClick(object sender, RoutedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem is Billing.Invoice inv)
            {
                ViewControl.DataContext = inv;
                ViewControl.Visibility = Visibility.Visible;
                InvoicesPanel.Visibility = Visibility.Hidden;
            
            }
        }
    }
}
