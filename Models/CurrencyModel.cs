using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CurrencyConverter
{
    public class CurrencyModel
    {
        public string result { get; set; }
        public Dictionary<string, decimal> conversion_rates { get; set; }
    }

    public class CurrencyService
    {
        private readonly HttpClient _client = new HttpClient();
        // ВАЖНО: Замените на свой реальный API-ключ с exchangerate-api.com
        private const string ApiKey = "ec6c90caf1fd40c95e7d2d9d";

        public async Task<Dictionary<string, decimal>> GetRates(string baseCurrency = "USD")
        {
            try
            {
                var url = $"https://v6.exchangerate-api.com/v6/{ApiKey}/latest/{baseCurrency}";

                // Добавляем заголовок для некоторых API (опционально)
                //_client.DefaultRequestHeaders.Clear();
                //_client.DefaultRequestHeaders.Add("Accept", "application/json");

                var response = await _client.GetAsync(url);

                // Если статус не 200 - читаем тело ошибки
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Ошибка HTTP {response.StatusCode}: {errorBody}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine(json);
                var data = JsonConvert.DeserializeObject<CurrencyModel>(json);

                // Проверяем, что API вернул успешный результат
                if (data?.result != "success" || data.conversion_rates == null || data.conversion_rates.Count == 0)
                {
                    Console.WriteLine("API вернул пустой или ошибочный ответ");
                    return null;
                }

                return data.conversion_rates;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Сетевая ошибка: {ex.Message}");
                return null;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Ошибка парсинга JSON: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
                return null;
            }
        }
    }
}