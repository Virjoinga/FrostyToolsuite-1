using FrostyEditor.Windows;
using System;
using System.Windows.Input;

namespace FrostyEditor.Commands
{
    class ExportModMenuItemCommand : ICommand
    {
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object parameter)
        {
            return (App.AssetManager != null && App.AssetManager.GetModifiedCount() != 0);
        }

        public void Execute(object parameter)
        {
            if (parameter is MainWindow window)
                window.ExportProjectMod();
        }
    }
}
