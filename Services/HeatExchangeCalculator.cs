
using HeatExchangeWebApp.Models;

namespace HeatExchangeWebApp.Services
{
    public interface IHeatExchangeCalculator
    {
        HeatExchangeResult Calculate(HeatExchangeInput input);
    }

    public class HeatExchangeCalculator : IHeatExchangeCalculator
    {
        public HeatExchangeResult Calculate(HeatExchangeInput input)
        {
            if (input.H0 <= 0 ||
                input.GasVelocity <= 0 ||
                input.GasHeatCapacity <= 0 ||
                input.MaterialFlow <= 0 ||
                input.MaterialHeatCapacity <= 0 ||
                input.AlphaV <= 0 ||
                input.Diameter <= 0)
            {
                throw new ArgumentException(
                    "Все геометрические и физические параметры должны быть положительными.");
            }

            // 1. Площадь поперечного сечения аппарата
            double sectionArea =
                Math.PI * Math.Pow(input.Diameter / 2.0, 2);

            // 2. Водяной эквивалент материала, кВт/К
            double wm =
                input.MaterialFlow * input.MaterialHeatCapacity;

            // 3. Водяной эквивалент газа, кВт/К
            double wg =
                input.GasVelocity *
                sectionArea *
                input.GasHeatCapacity;

            // 4. Отношение водяных эквивалентов
            double m = wm / wg;

            // 5. Полная относительная высота слоя
            double y0 =
                input.AlphaV * input.H0 /
                (input.GasVelocity *
                 input.GasHeatCapacity * 1000.0);

            // 6. Знаменатель аналитического решения
            double denominator =
                1.0 - m * Math.Exp((m - 1.0) * y0 / m);

            // Проверка особого случая m = 1
            bool equalCapacities = Math.Abs(m - 1.0) < 1e-7;

            if (!equalCapacities &&
                Math.Abs(denominator) < 1e-12)
            {
                throw new InvalidOperationException(
                    "Для введённых параметров аналитическое решение " +
                    "неустойчиво. Измените исходные данные.");
            }

            var result = new HeatExchangeResult
            {
                Input = input,
                SectionArea = sectionArea,
                MaterialWaterEquivalent = wm,
                GasWaterEquivalent = wg,
                CapacityRatio = m,
                RelativeLayerHeight = y0,
                Denominator = denominator
            };

            // Расчёт выполняется с шагом не более 0,5 м.
            // Обязательно включается последняя точка y = H0.
            int segments = Math.Max(
                1,
                (int)Math.Ceiling(input.H0 / 0.5)
            );

            for (int i = 0; i <= segments; i++)
            {
                double y = input.H0 * i / segments;

                // Относительная координата
                double Y =
                    input.AlphaV * y /
                    (input.GasVelocity *
                     input.GasHeatCapacity * 1000.0);

                double materialRelative;
                double gasRelative;

                if (equalCapacities)
                {
                    // Предельное решение при m = 1
                    materialRelative = Y / (1.0 + y0);

                    gasRelative =
                        (1.0 + Y) / (1.0 + y0);
                }
                else
                {
                    double exponent =
                        Math.Exp((m - 1.0) * Y / m);

                    materialRelative =
                        (1.0 - exponent) / denominator;

                    gasRelative =
                        (1.0 - m * exponent) / denominator;
                }

                // Фактическая температура материала
                double materialTemperature =
                    input.MaterialTemperature +
                    (input.GasTemperature -
                     input.MaterialTemperature) *
                    materialRelative;

                // Фактическая температура газа
                double gasTemperature =
                    input.MaterialTemperature +
                    (input.GasTemperature -
                     input.MaterialTemperature) *
                    gasRelative;

                // Разность температур
                double difference =
                    gasTemperature - materialTemperature;

                result.Points.Add(new HeatExchangePoint
                {
                    Y = y,
                    RelativeHeight = Y,
                    RelativeMaterialTemperature = materialRelative,
                    RelativeGasTemperature = gasRelative,
                    MaterialTemperature = materialTemperature,
                    GasTemperature = gasTemperature,
                    TemperatureDifference = difference
                });
            }

            // Температура материала на выходе:
            // нижняя граница слоя
            result.MaterialOutletTemperature =
                result.Points[^1].MaterialTemperature;

            // Температура газа на выходе:
            // верхняя граница слоя
            result.GasOutletTemperature =
                result.Points[0].GasTemperature;

            // Теплота, воспринятая материалом
            result.MaterialHeat =
                wm *
                (result.MaterialOutletTemperature -
                 input.MaterialTemperature);

            // Теплота, отданная газом
            result.GasHeat =
                wg *
                (input.GasTemperature -
                 result.GasOutletTemperature);

            // Абсолютная невязка теплового баланса
            result.BalanceError =
                Math.Abs(
                    result.MaterialHeat - result.GasHeat
                );

            return result;
        }
    }
}
