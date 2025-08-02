using System;
using System.Windows;
using System.Windows.Controls;

namespace FuelConsumptionCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double liters = double.Parse(LitersTextBox.Text);
                double kilometers = double.Parse(KilometersTextBox.Text);

                if (kilometers <= 0)
                {
                    MessageBox.Show("Пройденный путь должен быть больше 0!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                double consumption = (liters / kilometers) * 100;
                ResultTextBox.Text = consumption.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}