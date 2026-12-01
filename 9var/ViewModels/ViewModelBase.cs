using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _9var.ViewModels
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        // на это событие подписывается привязка wpf
        public event PropertyChangedEventHandler? PropertyChanged;

        // сообщает,что свойство изменилось
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // меняет поле и уведомляет только если значение новое
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
