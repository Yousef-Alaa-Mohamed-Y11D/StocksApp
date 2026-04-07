using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StocksApp.Models;
using StocksApp.Services;
using StocksApp.ServicesContracts;
using System.Text.Json;
using System.Threading.Tasks;

namespace StocksApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFinnhubService _finnhubService;
        private readonly IOptions<TradingOptions> _tradingOptions;

        public HomeController(IFinnhubService finnhubService , IOptions<TradingOptions> tradingOptionstrad )
        {
            _finnhubService = finnhubService;
           _tradingOptions = tradingOptionstrad;

        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {
         if(_tradingOptions.Value.DefaultStocksSymbol == null)
            {
                _tradingOptions.Value.DefaultStocksSymbol = "MSFT";
            }
         Dictionary<string , object>? responseDictionary =  await _finnhubService.GetStockPriecQuote(_tradingOptions.Value.DefaultStocksSymbol);
            Stock stock = new Stock()
            {
                StockSymbol = _tradingOptions.Value.DefaultStocksSymbol,

                CurrentPrice = ((JsonElement)responseDictionary["c"]).GetDouble(),

                //CurrentPrice = Convert.ToDouble(responseDictionary["c"]),   Error 

                LowestPrice = ((JsonElement)responseDictionary["l"]).GetDouble(),

                HighestPrice = ((JsonElement)responseDictionary["h"]).GetDouble(),

                OpenPrice = ((JsonElement)responseDictionary["o"]).GetDouble()
            };
            return View(stock);
        }
    }
}
