namespace StocksApp.ServicesContracts
{
    public interface IFinnhubService
    {
        Task<Dictionary<string, object>?> GetStockPriecQuote(string stockSymbol);
    }
}
