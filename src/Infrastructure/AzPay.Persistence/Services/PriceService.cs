using AzPay.Application.Abstracts.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class PriceService : IPriceService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public PriceService(IConfiguration config, HttpClient httpClient)
        {
            _config = config;
            _httpClient = httpClient;
        }

        public async Task<decimal> GetPriceAsync(string symbol)
        {
            var apiKey = _config["AlphaVantage:ApiKey"];
            var url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={apiKey}";

            var response = await _httpClient.GetFromJsonAsync<JsonElement>(url);
            var priceStr = response.GetProperty("Global Quote").GetProperty("05. price").GetString();

            return decimal.Parse(priceStr);
        }
    }
}
