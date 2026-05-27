using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogShow
{
    /// <summary>
    /// 对话框结果实现类
    /// </summary>
    public class DialogResult : IDialogResult
    {
        public ButtonResult Result { get; set; }
        public IDialogParameters Parameters { get; set; }

        public DialogResult()
        {
            Result = ButtonResult.None;
            Parameters = new DialogParameters();
        }

        public DialogResult(ButtonResult result) : this()
        {
            Result = result;
        }

        public DialogResult(ButtonResult result, IDialogParameters parameters) : this(result)
        {
            Parameters = parameters;
        }
    }
}
