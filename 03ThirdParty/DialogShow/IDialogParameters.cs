using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DialogShow
{
    /// <summary>
    /// 对话框参数接口
    /// </summary>
    public interface IDialogParameters
    {
        /// <summary>
        /// 添加参数
        /// </summary>
        void Add(string key, object value);

        /// <summary>
        /// 获取参数
        /// </summary>
        T GetValue<T>(string key);

        /// <summary>
        /// 是否包含参数
        /// </summary>
        bool ContainsKey(string key);

        /// <summary>
        /// 获取所有键
        /// </summary>
        IEnumerable<string> Keys { get; }
    }
}
