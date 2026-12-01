namespace _9var.Models
{
    public class TaxiCalculator
    {
        // минимальное допустимое значение для всех входных данных
        public const decimal MinValue = 0m;

        // отрицательные значения недопустимы
        public bool IsValid(decimal value) => value >= MinValue;

        // стоимость поездки без учета подачи
        public decimal CalculateRide(decimal distance, decimal pricePerKm) => distance * pricePerKm;

        // итоговая стоимость вместе с подачей
        public decimal CalculateTotal(decimal ride, decimal basePrice) => ride + basePrice;
    }
}
