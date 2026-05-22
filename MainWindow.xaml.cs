// MainWindow.xaml.cs
using CurrencyConverter;
using System;
using System.Windows;

namespace CurrencyConverterApp
{
    public partial class MainWindow : Window
    {
        private MainViewModel vm = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
            Loaded += async (s, e) => await vm.LoadRates();
        }

        private void ConvertClick(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(AmountBox.Text, out decimal amount))
            {
                ResultLabel.Text = "Введите число";
                return;
            }

            string from = FromBox.SelectedItem as string;
            string to = ToBox.SelectedItem as string;

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                ResultLabel.Text = "Выберите валюты";
                return;
            }

            try
            {
                decimal result = vm.Convert(amount, from, to);
                ResultLabel.Text = $"{amount} {from} = {result} {to}";
            }
            catch (Exception ex)
            {
                ResultLabel.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}