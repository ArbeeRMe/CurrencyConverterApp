using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CurrencyConverter
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private CurrencyService _service = new CurrencyService();
        private Dictionary<string, decimal> _rates;

        public Dictionary<string, decimal> Rates
        {
            get => _rates;
            set { _rates = value; OnPropertyChanged(); }
        }

        public async Task LoadRates()
        {
            Rates = await _service.GetRates("USD");
        }

        public decimal Convert(decimal amount, string from, string to)
        {
            if (Rates == null || !Rates.ContainsKey(from) || !Rates.ContainsKey(to))
                throw new Exception("Курсы не загружены");

            // Конвертация через базовую валюту (USD)
            decimal inUsd = amount / Rates[from];
            return Math.Round(inUsd * Rates[to], 2);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}