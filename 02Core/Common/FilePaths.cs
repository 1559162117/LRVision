using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class FilePaths
    {



        /// <summary>
        /// 程序根目录
        /// </summary>
        private static string BaseDir { get; set; } = AppDomain.CurrentDomain.BaseDirectory + "filename";

        /// <summary>
        /// Avalon布局文件
        /// </summary>
        public static string DockLayout { set; get; } = Path.Combine(FilePaths.BaseDir, "DockLayout.config");

        /// <summary>
        /// 默认项目路径
        /// </summary>
        public static string DefaultProjectDir { get; set; } = Path.Combine(FilePaths.BaseDir, "project");

        /// <summary>
        /// 系统配置文件
        /// </summary>
        public static string SysConfig { get; set; } = Path.Combine(FilePaths.DefaultProjectDir, "systemConfig.ini");



        /// <summary>
        /// logo图片文件
        /// </summary>
        public static string Logo { get; set; } = Path.Combine(FilePaths.BaseDir, "logo.png");


        /// <summary>
        /// 插件目录
        /// </summary>
        public static string PluginDir { get; set; } = AppDomain.CurrentDomain.BaseDirectory + "Plugins";




    }
}
