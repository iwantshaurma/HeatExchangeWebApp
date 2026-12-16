using System.ComponentModel.DataAnnotations;

namespace HeatExchangeWebApp.Models
{
    public class HeatExchangeInput
    {
        [Display(Name = "Высота слоя H₀, м")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.01, double.MaxValue,
            ErrorMessage = "Высота слоя должна быть не меньше 0,01 м.")]
        public double H0 { get; set; } = 3.0;

        [Display(Name = "Начальная температура материала t′, °C")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(-273.15, 3000,
            ErrorMessage = "Температура материала должна быть в диапазоне от -273,15 до 3000 °C.")]
        public double MaterialTemperature { get; set; } = 0;

        [Display(Name = "Начальная температура газа T′, °C")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(-273.15, 3000,
            ErrorMessage = "Температура газа должна быть в диапазоне от -273,15 до 3000 °C.")]
        public double GasTemperature { get; set; } = 750;

        [Display(Name = "Скорость газа wг, м/с")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.001, double.MaxValue,
            ErrorMessage = "Скорость газа должна быть не меньше 0,001 м/с.")]
        public double GasVelocity { get; set; } = 0.74;

        [Display(Name = "Теплоёмкость газа Cг, кДж/(м³·К)")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.001, double.MaxValue,
            ErrorMessage = "Теплоёмкость газа должна быть не меньше 0,001 кДж/(м³·К).")]
        public double GasHeatCapacity { get; set; } = 1.35;

        [Display(Name = "Расход материала Gм, кг/с")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.001, double.MaxValue,
            ErrorMessage = "Расход материала должен быть не меньше 0,001 кг/с.")]
        public double MaterialFlow { get; set; } = 1.68;

        [Display(Name = "Теплоёмкость материала Cм, кДж/(кг·К)")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.001, double.MaxValue,
            ErrorMessage = "Теплоёмкость материала должна быть не меньше 0,001 кДж/(кг·К).")]
        public double MaterialHeatCapacity { get; set; } = 1.49;

        [Display(Name = "Объёмный коэффициент теплоотдачи αV, Вт/(м³·К)")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.001, double.MaxValue,
            ErrorMessage = "Коэффициент теплоотдачи должен быть не меньше 0,001 Вт/(м³·К).")]
        public double AlphaV { get; set; } = 2440;

        [Display(Name = "Диаметр аппарата D, м")]
        [Required(ErrorMessage = "Поле «{0}» обязательно для заполнения.")]
        [Range(0.001, double.MaxValue,
            ErrorMessage = "Диаметр аппарата должен быть не меньше 0,001 м.")]
        public double Diameter { get; set; } = 2.2;
    }
}