using AddisEats.Service;
using AddisEats.Model;
using AddisEats.Middleware;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AddisEats.Authorization;
using Microsoft.AspNetCore.Authorization;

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


builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(
    options =>
    {
        options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

        options.AddPolicy("CanAccessCart", policy =>
        policy.RequireAuthenticatedUser()
              .AddRequirements(new CartOwnerRequirement()));

        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });

builder.Services.AddControllers();
builder.Services.AddScoped<CartModelRepositoryInterface, CartModel>();
builder.Services.AddScoped<CartServiceInterface, CartService>();
builder.Services.AddScoped<OrderItemInterface , OrderItemService>();
builder.Services.AddScoped<OrderItemModelInterface, OrderItemModel>();
builder.Services.AddScoped<TokenServiceInterface , TokenService>();
builder.Services.AddScoped<AuthServiceInterface, AuthService>();
builder.Services.AddSingleton<IAuthorizationHandler, CartOwnerHandler>();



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

