using System;
using System.Windows.Input;

namespace filmy.Helpers
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _executeAction;
        private readonly Func<object?, bool>? _canExecuteFunc;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _executeAction = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecuteFunc = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecuteFunc?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            _executeAction(parameter);
        }

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}