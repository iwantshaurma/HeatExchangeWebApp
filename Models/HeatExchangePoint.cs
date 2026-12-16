
namespace HeatExchangeWebApp.Models
{
    public class HeatExchangePoint
    {
        public double Y { get; set; }

        public double RelativeHeight { get; set; }

        public double RelativeMaterialTemperature { get; set; }

        public double RelativeGasTemperature { get; set; }

        public double MaterialTemperature { get; set; }

        public double GasTemperature { get; set; }

        public double TemperatureDifference { get; set; }
    }
}
