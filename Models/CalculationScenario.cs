
namespace HeatExchangeWebApp.Models
{
    public class CalculationScenario
    {
        public int Id { get; set; }

        // Название варианта расчёта
        public string Name { get; set; } = string.Empty;

        // Дата сохранения
        public DateTime CreatedAt { get; set; }

        // Идентификатор владельца расчёта
        public string UserId { get; set; } = string.Empty;

        // Исходные параметры
        public string InputJson { get; set; } = string.Empty;

        // Результаты расчёта
        public string ResultJson { get; set; } = string.Empty;
    }
}
