using Microsoft.EntityFrameworkCore;
using SmartGrocery.API.Models;
using SmartGrocery.API.Models.Enums; // <-- Добавь using для папки с Enum
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Разрешаем React (порт 5173) обращаться к нашему API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // Адрес твоего React
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// --- НАСТРОЙКА ПОДКЛЮЧЕНИЯ К БД (DI) ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);

// Вот эта часть теперь будет работать, т.к. мы создали Enum-ы в C#
dataSourceBuilder.MapEnum<UserRole>("user_role");
dataSourceBuilder.MapEnum<UnitType>("unit_type");
dataSourceBuilder.MapEnum<OrderStatus>("order_status");

dataSourceBuilder.EnableUnmappedTypes();

var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<SmartGroceryDbContext>(options =>
    options.UseNpgsql(dataSource, npgsqlOptions =>
    {
        npgsqlOptions.MapEnum<UserRole>("user_role");
        npgsqlOptions.MapEnum<UnitType>("unit_type");
        npgsqlOptions.MapEnum<OrderStatus>("order_status");
    }));
// ----------------------------------------

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();

var app = builder.Build();

app.UseCors("AllowReactApp"); // Включаем правило CORS

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // <-- Создает файл swagger.json
    app.UseSwaggerUI(); // <-- Создает красивый HTML-интерфейс для этого файла
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
