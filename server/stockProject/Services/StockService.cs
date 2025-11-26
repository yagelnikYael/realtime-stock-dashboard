using stockProject.Models;
using System.Text.Json;

namespace stockProject.Services
{
    public class StockService : IStockService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "7WNRO89ICCSIO8YT"; //M97AB9PGRJN26467

        public StockService(HttpClient httpClient) 
        { 
            _httpClient = httpClient;
        }
        public async Task<StockDataDto> GetStockDataAsync(string symbol, string range)
        {
            string url = $"https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol={symbol}&apikey={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JsonDocument.Parse(content);
            var root = json.RootElement;

            if (!root.TryGetProperty("Time Series (Daily)", out JsonElement timeSeries))
                throw new Exception("לא נמצאו נתוני מניות");

            var dates = new List<string>();
            var prices = new List<double>();

            var now = DateTime.UtcNow.Date;
            int daysBack = range switch
            {
                "week" => 7,
                "month" => 30,
                "year" => 365,
                _ => 7 // ברירת מחדל לשבוע
            };

            foreach (var day in timeSeries.EnumerateObject())
            {
                var dateStr = day.Name; // "2025-04-21"
                if (DateTime.TryParse(dateStr, out var date))
                {
                    if ((now - date).TotalDays <= daysBack)
                    {
                        if (day.Value.TryGetProperty("4. close", out var closeValue))
                        {
                            if (double.TryParse(closeValue.GetString(), out var price))
                            {
                                dates.Add(dateStr);
                                prices.Add(price);
                            }
                        }
                    }
                }
            }
            dates.Reverse();
            prices.Reverse();

            return new StockDataDto
            {
                Dates = dates,
                Prices = prices
            };
        }
    }
}
