using OrdersService.Clients;
using OrdersService.Data;
using OrdersService.Services;

var builder = WebApplication.CreateBuilder(args);

// orders-service listens on :5002. catalog-service is on :5001.
builder.WebHost.UseUrls("http://localhost:5002");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HTTP client used to enrich order lines with product data from catalog-service.
var catalogBaseUrl = builder.Configuration["Services:Catalog:BaseUrl"]
                     ?? "http://localhost:5001";
builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(client =>
{
    client.BaseAddress = new Uri(catalogBaseUrl);
});

// In-memory order persistence is a process-wide singleton; the order service
// itself is scoped per request.
builder.Services.AddSingleton<IOrderStore, OrderStore>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
