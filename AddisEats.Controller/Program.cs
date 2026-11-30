using AddisEats.Service;
using AddisEats.Model;
using AddisEats.Middleware;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "AddisEats API",
            Version = "v1",
            Description = "API endpoints for menu browsing, shopping carts, and order placement."
        });
    });
builder.Services.AddControllers();
builder.Services.AddScoped<CartModelRepositoryInterface, CartModel>();
builder.Services.AddScoped<CartServiceInterface, CartService>();
builder.Services.AddScoped<OrderItemInterface , OrderItemService>();
builder.Services.AddScoped<OrderItemModelInterface, OrderItemModel>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();


app.MapGet("/", () =>
{
    return "Hello World";
});



app.Run();

