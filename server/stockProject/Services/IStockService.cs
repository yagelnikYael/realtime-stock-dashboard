using stockProject.Models;

namespace stockProject.Services
{
    public interface IStockService
    {
        Task<StockDataDto> GetStockDataAsync(string symbol, string range);
    }
}
