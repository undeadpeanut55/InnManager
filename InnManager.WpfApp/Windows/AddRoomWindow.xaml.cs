using InnManager.Enums;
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
using System.Windows.Shapes;

namespace InnManager.WpfApp
{
    /// <summary>
    /// Interaction logic for AddRoomWindow.xaml
    /// </summary>
    public partial class AddRoomWindow : Window
    {
        public AddRoomWindow()
        {
            InitializeComponent();
        }

        public void HandleCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        public void HandleAddRoomClick(object sender, RoutedEventArgs e)
        {
            if (DataContext is InnManager.Hotels.Hotel hotel)
            {
                int capacity;

                if (!CapacityValidation(CapacityInput.Text, out capacity))
                {
                    var invalidDataWin = new DataInvalidWindow();
                    invalidDataWin.DescriptionBlock.Text = "Capacity Invalid";
                    invalidDataWin.ShowDialog();
                    return;
                }

                decimal rate;

                if (!RateValidation(RateInput.Text, out rate))
                {
                    var invalidDataWin = new DataInvalidWindow();
                    invalidDataWin.DescriptionBlock.Text = "Rate Invalid";
                    invalidDataWin.ShowDialog();
                    return;
                }

                int floorNum;
                
                if(!FloorNumValidation(FloorInput.Text, out floorNum))
                {
                    var invalidDataWin = new DataInvalidWindow();
                    invalidDataWin.DescriptionBlock.Text = "Floor Number Invalid";
                    invalidDataWin.ShowDialog();
                    return;
                }

                var room = new InnManager.Rooms.Room()
                {
                    RoomNumber = RoomNumberInput.Text,
                    RoomType = (RoomType)RoomTypeInput.SelectedItem,
                    Floor = floorNum,
                    NightlyRate = rate,
                    Capacity = capacity,
                    Status = (RoomStatus)StatusInput.SelectedItem,
                    IsClean = IsCleanCheckBox.IsChecked ?? false,
                    HasBalcony = HasBalconyCheckBox.IsChecked ?? false
                };
                room.PropertyChanged += hotel.HandleRoomPropertyChange;
                hotel.Rooms.Add(room);
                Close();
            }
            else
            {
                var invalidDataWin = new DataInvalidWindow();
                invalidDataWin.DescriptionBlock.Text = "No Hotel Assigned";
                invalidDataWin.ShowDialog();
                Close();
            }

        }

        private bool CapacityValidation(string input, out int result)
        {
            if(int.TryParse(input, out result)
                && result > 0)
                return true;
            else
                return false;
        }

        private bool RateValidation(string input, out decimal result)
        {
            if(decimal.TryParse(input, out result)
                && result > 0)
                return true;
            else
                return false;
        }

        private bool FloorNumValidation(string inputText, out int result)
        {
            if (int.TryParse(inputText, out result)
                && result >0)
                return true;
            else
                return false;
        }
    }
}
