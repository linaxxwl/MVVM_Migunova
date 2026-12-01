using _9var.Models;

namespace _9var.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly TaxiCalculator _calculator = new();

        // введенный текст с начальными значениями
        private string _distance = "10";
        private string _basePrice = "100";
        private string _pricePerKm = "30";

        // результаты последнего успешного расчета
        private decimal _ride;
        private decimal _total;

        private string _errorText = "";

        public string Distance
        {
            get => _distance;
            set
            {
                if (SetProperty(ref _distance, value))
                    Calculate();
            }
        }

        public string BasePrice
        {
            get => _basePrice;
            set
            {
                if (SetProperty(ref _basePrice, value))
                    Calculate();
            }
        }

        public string PricePerKm
        {
            get => _pricePerKm;
            set
            {
                if (SetProperty(ref _pricePerKm, value))
                    Calculate();
            }
        }

        // вычисляемые свойства только для чтения
        public string RideText => $"Поездка: {_ride:N2}";
        public string TotalText => $"Итого: {_total:N2}";

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public MainWindowViewModel()
        {
            // расчет при запуске
            Calculate();
        }

        // преобразует текст в число и проверяет его
        private bool TryReadValue(string text, string fieldName, out decimal value)
        {
            if (decimal.TryParse(text, out value) && _calculator.IsValid(value))
                return true;

            ErrorText = $"{fieldName} >= {TaxiCalculator.MinValue}";
            return false;
        }

        private void Calculate()
        {
            ErrorText = "";

            // при первой ошибке остальные поля не проверяются
            if (!TryReadValue(Distance, "Расстояние", out var distance)) return;
            if (!TryReadValue(BasePrice, "Подача", out var basePrice)) return;
            if (!TryReadValue(PricePerKm, "Цена/км", out var pricePerKm)) return;

            _ride = _calculator.CalculateRide(distance, pricePerKm);
            _total = _calculator.CalculateTotal(_ride, basePrice);

            // сообщаем окну,что результаты изменились
            OnPropertyChanged(nameof(RideText));
            OnPropertyChanged(nameof(TotalText));
        }
    }
}
