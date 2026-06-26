using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HabitTracker.Helpers
{
    /// <summary>
    /// Base class for all ViewModels.
    /// Provides property change notifications
    /// required for WPF data binding.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
