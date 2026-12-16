using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using HeatExchangeWebApp.Data;
using HeatExchangeWebApp.Models;
using HeatExchangeWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeWebApp.Controllers
{

    [Authorize]
    public class HomeController : Controller
    {
        private readonly IHeatExchangeCalculator _calculator;
        private readonly HeatExchangeDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        private readonly JsonSerializerOptions _jsonOptions =
            new(JsonSerializerDefaults.Web);

        public HomeController(
            IHeatExchangeCalculator calculator,
            HeatExchangeDbContext db,
            UserManager<IdentityUser> userManager)
        {
            _calculator = calculator;
            _db = db;
            _userManager = userManager;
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
                    "Проверьте исходные данные.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = _calculator.Calculate(input);

                // Получаем идентификатор текущего пользователя
                string userId = _userManager.GetUserId(User)!;

                var scenario = new CalculationScenario
                {
                    Name = name.Trim(),

                    CreatedAt = DateTime.Now,

                    // Привязываем расчёт к его владельцу
                    UserId = userId,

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
                    "Расчёт успешно сохранён в вашей истории.";

                return RedirectToAction(nameof(Scenarios));
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Не удалось сохранить расчёт.";

                return RedirectToAction(nameof(Index));
            }
        }


        // Список сохранённых вариантов
        [HttpGet]
        public async Task<IActionResult> Scenarios()
        {
            string userId = _userManager.GetUserId(User)!;

            var scenarios = await _db.Scenarios
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .ToListAsync();

            return View(scenarios);
        }


        // Просмотр сохранённого расчёта

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            string userId = _userManager.GetUserId(User)!;

            // Ищем расчёт одновременно по ID и владельцу
            var scenario = await _db.Scenarios
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == id && x.UserId == userId
                );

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
            string userId = _userManager.GetUserId(User)!;

            // Разрешено удалять только собственные расчёты
            var scenario = await _db.Scenarios
                .FirstOrDefaultAsync(
                    x => x.Id == id && x.UserId == userId
                );

            if (scenario == null)
            {
                return NotFound();
            }

            _db.Scenarios.Remove(scenario);

            await _db.SaveChangesAsync();

            TempData["Success"] =
                "Расчёт успешно удалён.";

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
