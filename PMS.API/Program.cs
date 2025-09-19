using Microsoft.EntityFrameworkCore;
using PMS.API.Middleware;
using PMS.Business.Interfaces;
using PMS.Business.Services;
using PMS.DataAccess;
using PMS.DataAccess.Repositories;
using PMS.DataAccess.Repositories.Interfaces;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

/////////////////////////////////////////////////////////////////////
// Services Registration
/////////////////////////////////////////////////////////////////////

// Database Context
builder.Services.AddDbContext<PmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(PMS.Business.Mappings.PaintProductProfile));
builder.Services.AddAutoMapper(typeof(PMS.Business.Mappings.PaintProductStockProfile));

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console() // Console logging
    .CreateLogger();

builder.Host.UseSerilog();

// Services
builder.Services.AddScoped<IPaintProductService, PaintProductService>();
builder.Services.AddScoped<IPaintProductStockService, PaintProductStockService>();

// Repositories
builder.Services.AddScoped<IPaintProductRepository, PaintProductRepository>();
builder.Services.AddScoped<IPaintProductStockRepository, PaintProductStockRepository>();

// Controllers
builder.Services.AddControllers();

// Swagger API documentation
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Global error handling middleware
app.UseMiddleware<GlobalErrorHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
