using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    /// <summary>
    /// 加载时读取到的插件模块信息类
    /// </summary>
    public class ModuleInfo
    {
        /// <summary>
        /// 插件分类
        /// </summary>
        public string PluginCategory { get; set; }

        /// <summary>
        /// 插件名称，必须唯一
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 插件图标
        /// </summary>
        public string Icon { get; set; }


        /// <summary>
        /// 插件类型
        /// </summary>
        public Type PluginType { set; get; }

    }
}
