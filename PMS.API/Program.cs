using Microsoft.EntityFrameworkCore;
using PMS.Business.Interfaces;
using PMS.Business.Services;
using PMS.DataAccess;
using PMS.DataAccess.Repositories;
using PMS.DataAccess.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

/////////////////////////////////////////////////////////////////////
// Services Registration
/////////////////////////////////////////////////////////////////////

// Database Context
builder.Services.AddDbContext<PmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(PMS.Business.Mappings.PaintProductProfile));

// Services
builder.Services.AddScoped<IPaintProductService, PaintProductService>();

// Repositories
builder.Services.AddScoped<IPaintProductRepository, PaintProductRepository>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
