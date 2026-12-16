
namespace HeatExchangeWebApp.Models
{
    public class CalculationScenario
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public string InputJson { get; set; } = string.Empty;

        public string ResultJson { get; set; } = string.Empty;
    }
}
