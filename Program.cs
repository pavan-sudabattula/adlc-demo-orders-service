using Microsoft.EntityFrameworkCore;
using OrdersService.Clients;
using OrdersService.Data;
using OrdersService.Services;
using ShopFlow.Contracts;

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

// EF Core / SQLite order persistence.
var connectionString = builder.Configuration.GetConnectionString("OrdersDatabase")
                       ?? "Data Source=orders.db";
builder.Services.AddDbContext<OrdersDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IOrderStore, SqliteOrderStore>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Ensure the database exists and is seeded with one sample order so that
// GET /api/orders returns data on a fresh start.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    db.Database.EnsureCreated();

    if (!db.Orders.Any())
    {
        db.Orders.Add(new OrderEntity
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            CustomerEmail = "sample.customer@shopflow.example",
            Status = OrderStatus.Confirmed,
            Lines =
            {
                new OrderLineEntity
                {
                    ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "ShopFlow Sample Widget",
                    Price = 29.99m,
                    Quantity = 2,
                },
            },
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
