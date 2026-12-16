
using System.Text.Json;
using HeatExchangeWebApp.Data;
using HeatExchangeWebApp.Models;
using HeatExchangeWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHeatExchangeCalculator _calculator;
        private readonly HeatExchangeDbContext _db;

        private readonly JsonSerializerOptions _jsonOptions =
            new(JsonSerializerDefaults.Web);

        public HomeController(
            IHeatExchangeCalculator calculator,
            HeatExchangeDbContext db)
        {
            _calculator = calculator;
            _db = db;
        }

        // Главная страница с исходными данными
        [HttpGet]
        public IActionResult Index()
        {
            return View(new HeatExchangeInput());
        }

        // Выполнение расчёта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Calculate(HeatExchangeInput input)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", input);
            }

            try
            {
                var result = _calculator.Calculate(input);

                return View("Result", result);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Ошибка расчёта: " + ex.Message
                );

                return View("Index", input);
            }
        }

        // Сохранение рассчитанного варианта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(
            string name,
            [Bind(Prefix = "Input")] HeatExchangeInput input)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] =
                    "Введите название варианта расчёта.";

                return RedirectToAction(nameof(Index));
            }

            if (name.Length > 100)
            {
                TempData["Error"] =
                    "Название не должно превышать 100 символов.";

                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    "Не удалось сохранить вариант. Проверьте данные.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = _calculator.Calculate(input);

                var scenario = new CalculationScenario
                {
                    Name = name.Trim(),
                    CreatedAt = DateTime.Now,

                    InputJson = JsonSerializer.Serialize(
                        input, _jsonOptions
                    ),

                    ResultJson = JsonSerializer.Serialize(
                        result, _jsonOptions
                    )
                };

                _db.Scenarios.Add(scenario);

                await _db.SaveChangesAsync();

                TempData["Success"] =
                    "Вариант расчёта успешно сохранён.";

                return RedirectToAction(nameof(Scenarios));
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "При сохранении расчёта произошла ошибка.";

                return RedirectToAction(nameof(Index));
            }
        }

        // Список сохранённых вариантов
        [HttpGet]
        public async Task<IActionResult> Scenarios()
        {
            var scenarios = await _db.Scenarios
                .AsNoTracking()
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .ToListAsync();

            return View(scenarios);
        }

        // Просмотр сохранённого расчёта
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var scenario = await _db.Scenarios
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (scenario == null)
            {
                return NotFound();
            }

            try
            {
                var result =
                    JsonSerializer.Deserialize<HeatExchangeResult>(
                        scenario.ResultJson,
                        _jsonOptions
                    );

                if (result == null)
                {
                    return NotFound();
                }

                ViewBag.ScenarioName = scenario.Name;

                return View(result);
            }
            catch (JsonException)
            {
                return BadRequest(
                    "Не удалось прочитать сохранённый результат."
                );
            }
        }

        // Удаление сохранённого варианта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var scenario = await _db.Scenarios
                .FirstOrDefaultAsync(x => x.Id == id);

            if (scenario == null)
            {
                return NotFound();
            }

            _db.Scenarios.Remove(scenario);

            await _db.SaveChangesAsync();

            TempData["Success"] =
                "Вариант расчёта удалён.";

            return RedirectToAction(nameof(Scenarios));
        }

        // Страница ошибки
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
