
using HeatExchangeWebApp.Data;
using HeatExchangeWebApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Регистрация MVC
builder.Services.AddControllersWithViews();

// Подключение базы данных SQLite
builder.Services.AddDbContext<HeatExchangeDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Регистрация расчётного сервиса
builder.Services.AddScoped<
    IHeatExchangeCalculator,
    HeatExchangeCalculator
>();

var app = builder.Build();

// Создание базы данных при первом запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<HeatExchangeDbContext>();

    db.Database.EnsureCreated();
}

// Настройки обработки запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Настройка маршрута MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
