using System.Globalization;
using HeatExchangeWebApp.Data;
using HeatExchangeWebApp.Services;
using Microsoft.EntityFrameworkCore;

var ruCulture = new CultureInfo("ru-RU");
CultureInfo.DefaultThreadCurrentCulture = ruCulture;
CultureInfo.DefaultThreadCurrentUICulture = ruCulture;

var builder = WebApplication.CreateBuilder(args);

// Регистрация MVC + переопределение сообщения привязки модели
builder.Services.AddControllersWithViews()
    .AddMvcOptions(options =>
    {
        options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(
            _ => "Поле обязательно для заполнения."
        );
    });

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();