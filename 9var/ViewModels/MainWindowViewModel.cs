using System.Windows;
using System.Runtime.InteropServices;
using _9var.Commands;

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
            set => SetProperty(ref _distance, value);
        }

        public string BasePrice
        {
            get => _basePrice;
            set => SetProperty(ref _basePrice, value);
        }

        public string PricePerKm
        {
            get => _pricePerKm;
            set => SetProperty(ref _pricePerKm, value);
        }
        public decimal TotalPrice
        {
            get => _total;
            private set
            {
                if (SetProperty(ref _total, value))
                {
                    OnPropertyChanged(nameof(TotalText));

                    // проверяем, можно ли теперь копировать
                    CopyCommand.RaiseCanExecuteChanged();
                }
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

        public RelayCommand CalculateCommand { get; }
        public RelayCommand ResetCommand { get; }
        public RelayCommand CopyCommand { get; }

        public MainWindowViewModel()
        {
            // связываем команды с методами
            CalculateCommand = new RelayCommand(Calculate);
            ResetCommand = new RelayCommand(Reset);
            CopyCommand = new RelayCommand(Copy, () => TotalPrice > 0);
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
            TotalPrice = _calculator.CalculateTotal(_ride, basePrice);

            // сообщаем окну,что результаты изменились
            OnPropertyChanged(nameof(RideText));
        }

            private void Reset()
        {
            Distance = "10";
            BasePrice = "100";
            PricePerKm = "30";

            _ride = 0m;
            OnPropertyChanged(nameof(RideText));
            TotalPrice = 0m;

            ErrorText = "";
        }

        private void Copy()
        {
            try
            {
                // копируем итоговую стоимость в буфер обмена
                Clipboard.SetDataObject(TotalPrice.ToString("N2"), false);
                ErrorText = "";
            }
            catch (COMException)
            {
                // буфер может быть занят другой программой
                ErrorText = "Не удалось скопировать, повторите";
            }
        }
    }
}
