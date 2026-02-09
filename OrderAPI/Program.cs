using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderAPI.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<OrderAPIContext>(options =>
    options.UseInMemoryDatabase(builder.Configuration.GetConnectionString("OrderAPIContext") ?? throw new InvalidOperationException("Connection string 'OrderAPIContext' not found.")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();
// Add Middleware in Program.cs
app.UseMiddleware<OrderAPI.Middleware.ExceptionMiddleware>();

app.MapControllers();

app.Run();
