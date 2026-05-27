using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogShow
{
    /// <summary>
    /// 对话框结果接口
    /// </summary>
    public interface IDialogResult
    {
        /// <summary>
        /// 结果状态
        /// </summary>
        ButtonResult Result { get; set; }

        /// <summary>
        /// 参数
        /// </summary>
        IDialogParameters Parameters { get; set; }
    }
}
