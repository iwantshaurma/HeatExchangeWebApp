
using System.ComponentModel.DataAnnotations;

namespace HeatExchangeWebApp.Models
{
    public class HeatExchangeInput
    {
        [Display(Name = "Высота слоя H₀, м")]
        [Range(0.01, 100, ErrorMessage = "Высота слоя должна быть больше 0.")]
        public double H0 { get; set; } = 3.0;

        [Display(Name = "Начальная температура материала t′, °C")]
        [Range(-273.15, 3000, ErrorMessage = "Недопустимая температура материала.")]
        public double MaterialTemperature { get; set; } = 0;

        [Display(Name = "Начальная температура газа T′, °C")]
        [Range(-273.15, 3000, ErrorMessage = "Недопустимая температура газа.")]
        public double GasTemperature { get; set; } = 750;

        [Display(Name = "Скорость газа wг, м/с")]
        [Range(0.001, 100, ErrorMessage = "Скорость газа должна быть больше 0.")]
        public double GasVelocity { get; set; } = 0.74;

        [Display(Name = "Теплоёмкость газа Cг, кДж/(м³·К)")]
        [Range(0.001, 100, ErrorMessage = "Теплоёмкость газа должна быть больше 0.")]
        public double GasHeatCapacity { get; set; } = 1.35;

        [Display(Name = "Расход материала Gм, кг/с")]
        [Range(0.001, 10000, ErrorMessage = "Расход материала должен быть больше 0.")]
        public double MaterialFlow { get; set; } = 1.68;

        [Display(Name = "Теплоёмкость материала Cм, кДж/(кг·К)")]
        [Range(0.001, 100, ErrorMessage = "Теплоёмкость материала должна быть больше 0.")]
        public double MaterialHeatCapacity { get; set; } = 1.49;

        [Display(Name = "Объёмный коэффициент теплоотдачи αV, Вт/(м³·К)")]
        [Range(0.001, 1000000, ErrorMessage = "Коэффициент теплоотдачи должен быть больше 0.")]
        public double AlphaV { get; set; } = 2440;

        [Display(Name = "Диаметр аппарата D, м")]
        [Range(0.001, 100, ErrorMessage = "Диаметр должен быть больше 0.")]
        public double Diameter { get; set; } = 2.2;
    }
}
