using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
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
    /// Interaction logic for InvoiceViewControl.xaml
    /// </summary>
    public partial class InvoiceViewControl : UserControl
    {
        public event EventHandler? BackRequested;


        public InvoiceViewControl()
        {
            InitializeComponent();
        }

        public void HandleBackClick(object? sender, RoutedEventArgs e)
        {


            BackRequested?.Invoke(this, EventArgs.Empty);
        }

    }
}
