
namespace HeatExchangeWebApp.Models
{
    public class HeatExchangeResult
    {
        public HeatExchangeInput Input { get; set; } = new();

        public double SectionArea { get; set; }

        public double MaterialWaterEquivalent { get; set; }

        public double GasWaterEquivalent { get; set; }

        public double CapacityRatio { get; set; }

        public double RelativeLayerHeight { get; set; }

        public double Denominator { get; set; }

        public double MaterialOutletTemperature { get; set; }

        public double GasOutletTemperature { get; set; }

        public double MaterialHeat { get; set; }

        public double GasHeat { get; set; }

        public double BalanceError { get; set; }

        public List<HeatExchangePoint> Points { get; set; } = new();
    }
}
