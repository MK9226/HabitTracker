using System;
using System.Windows.Input;

namespace HabitTracker.Helpers
{
    /// <summary>
    /// A reusable command implementation used for WPF MVVM bindings.
    /// </summary>
    public class RelayCommand : ICommand
    { 
        private readonly Action<object?>? _executeWithParam;
        private readonly Action? _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action execute)
        {
            _execute = execute;
        }

        public RelayCommand(Action<object?> execute)
        {
            _executeWithParam = execute;
        }

        public RelayCommand(Action<object?> execute,
            Func<object?, bool> canExecute)
        {
            _executeWithParam = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            if(_execute != null)
            {
                _execute();
                return;
            }
               
            _executeWithParam?.Invoke(parameter);
           
        }

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
