using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Base
{

    public class BaseCommand : ICommand

    {
        private Action<object> DoExecute { get; set; }

        private Func<object, bool> DoCanExecute { set; get; }

        public event EventHandler? CanExecuteChanged;

        public void OnCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, new EventArgs());
        }
        public BaseCommand(Action<object> doExecute)
        {
            DoExecute = doExecute;
            DoCanExecute = new Func<object, bool>(o => true);
        }
        public BaseCommand(Action<object> doExecute, Func<object, bool> doCanExecute)
        {
            DoExecute = doExecute;
            DoCanExecute = doCanExecute;
        }

        private BaseCommand()
        {
        }

        public bool CanExecute(object? parameter)
        {
            return DoCanExecute?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            DoExecute?.Invoke(parameter);
        }
    }
}
