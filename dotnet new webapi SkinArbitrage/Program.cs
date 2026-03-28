using System.Net;
using WebApp.Interfaces;
using WebApp.Providers;
using WebApp.Services;

using dotnet_new_webapi_SkinArbitrage.Components;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();
builder.Services.AddMemoryCache();

builder.Services.AddHttpClient("MarketClient")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AutomaticDecompression = DecompressionMethods.All
    });


builder.Services.AddScoped<IMarketProvider, DMarketProvider>();
builder.Services.AddScoped<IMarketProvider, LootFarmProvider>();
builder.Services.AddScoped<IMarketProvider, TradeItProvider>();
builder.Services.AddScoped<IMarketProvider, SteamProvider>();


builder.Services.AddScoped<ComparisonService>();
builder.Services.AddHostedService<MarketBackgroundService>();

var app = builder.Build();


app.UseStaticFiles();


app.UseAntiforgery();

app.MapControllers();


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();