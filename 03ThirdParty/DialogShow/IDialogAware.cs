using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogShow
{
    /// <summary>
    /// 对话框感知接口
    /// </summary>
    public interface IDialogAware
    {
        

        /// <summary>
        /// 是否可以关闭对话框
        /// </summary>
        bool CanCloseDialog();

        /// <summary>
        /// 关闭对话框时触发
        /// </summary>
        void OnDialogClosed();

        /// <summary>
        /// 打开对话框时触发
        /// </summary>
        void OnDialogOpened(IDialogParameters parameters);

        /// <summary>
        /// 请求关闭对话框事件
        /// </summary>
        event Action<IDialogResult> RequestClose;
    }
}
