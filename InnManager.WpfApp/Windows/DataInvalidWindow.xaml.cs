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
    /// Interaction logic for DataInvalidWindow.xaml
    /// </summary>
    public partial class DataInvalidWindow : Window
    {
        public DataInvalidWindow()
        {
            InitializeComponent();

        }

        public void HandleCloseClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
