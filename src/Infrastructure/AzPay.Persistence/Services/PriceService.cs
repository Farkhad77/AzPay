using AzPay.Application.Abstracts.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class PriceService : IPriceService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public PriceService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["AlphaVantage:ApiKey"];
        }

        public async Task<decimal> GetPriceAsync(string symbol)
        {
            var url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_apiKey}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"AlphaVantage API error: {response.StatusCode}");
            }

            var content = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            if (root.TryGetProperty("Global Quote", out var quote) &&
                quote.TryGetProperty("05. price", out var priceProp))
            {
                var priceStr = priceProp.GetString();

                if (decimal.TryParse(priceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                {
                    return price;
                }

                throw new Exception($"Price parse error: {priceStr}");
            }

            throw new Exception($"Price not found for {symbol}. Response: {content}");
        }
    }
}
