using Base;
using DialogShow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DialogView
{
    public class ModifyNameViewModel : BaseNotifyPropertyChanged, IDialogAware
    {
        public event Action<IDialogResult> RequestClose;

        #region 属性
        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value;OnPropertyChanged(); }
        }

        public ICommand  OKCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        #endregion

        public ModifyNameViewModel()
        {
                OKCommand=new BaseCommand(OnOKCommand );
            CancelCommand = new BaseCommand(OnCancelCommand);
        }

        private void OnCancelCommand(object obj)
        {
            RequestClose.Invoke(new DialogResult(ButtonResult.Cancel));
        }

        private void OnOKCommand(object obj)
        {
            if (string.IsNullOrEmpty(Name))
                return;
            IDialogParameters dialogParameters = new DialogParameters();
            dialogParameters.Add("Name", Name);
            RequestClose.Invoke( new DialogResult(ButtonResult.OK, dialogParameters));
        }

        public bool CanCloseDialog()
        {
           return true;
        }

        public void OnDialogClosed()
        {

           RequestClose.Invoke(new DialogResult(ButtonResult.OK));
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
           
        }
    }
}
