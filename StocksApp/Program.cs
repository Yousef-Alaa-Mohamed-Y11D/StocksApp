using StocksApp;
using StocksApp.Services;
using StocksApp.ServicesContracts;

var builder = WebApplication.CreateBuilder(args);
//services
builder.Services.AddControllersWithViews();
//Add Services http client
builder.Services.AddHttpClient();
builder.Services.AddScoped<IFinnhubService , FinnhubService>();
var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();
