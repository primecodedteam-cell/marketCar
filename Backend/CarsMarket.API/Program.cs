using CarsMarket.Application.Interfaces;
using CarsMarket.Infrastructure.Data.Context;
using CarsMarket.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization; // 1. إضافة مكتبة التعامل مع JSON

var builder = WebApplication.CreateBuilder(args);

// 2. تعديل الـ Controllers لتجاهل التكرار في العلاقات (حل مشكلة 500)
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true;
});

// 3. إعداد الاتصال بقاعدة البيانات
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<VehicleMarketplaceContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 4. تسجيل الـ Repositories
builder.Services.AddScoped<IBrandRepository, BrandRepository>();

// 5. إعداد الـ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// إعدادات بيئة التطوير
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();