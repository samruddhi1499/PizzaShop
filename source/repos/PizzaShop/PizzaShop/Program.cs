using Microsoft.EntityFrameworkCore;
using PizzaShop.Models;
using PizzaShop.Security.Authentication;

var builder = WebApplication.CreateBuilder(args);


// Entity Framework setup
builder.Services.AddDbContext<DemoPizzaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Allow CORS (if needed)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
     
                        
                        .AllowAnyMethod());
});

builder.Services.AddAuthentication("Basic")
    .AddScheme<BasicAuthenticationOptions, BasicAuthenticationHandler>("Basic", options =>
    {
        options.Username = "admin";
        options.Password = "password123";
    });

builder.Services.AddControllers();
builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware
app.UseStaticFiles(); // for wwwroot static files (index.html)

app.UseCors();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
