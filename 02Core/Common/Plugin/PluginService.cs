using Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Common
{
    /// <summary>
    /// 插件初始化
    /// </summary>
    public class PluginService
    {
        /// <summary>
        /// 存储插件信息的字典
        /// </summary>
        public readonly static List<ModuleInfo> pluginList = new List<ModuleInfo>();

        public static void InitPlugin()
        {
            //判断目录是否存在
            if (!Directory.Exists(FilePaths.PluginDir))
            {
                MessageBox.Show("对应插件目录Plugins不存在,程序退出", "程序错误");
                Application.Current.Shutdown();
                return;
            }
            //遍历当前目录下的所有文件
            foreach (var file in Directory.GetFiles(FilePaths.PluginDir))
            {
                //获取文件信息
                var fileInfo = new FileInfo(file);
                //判断是否为插件文件
                if (!fileInfo.Name.StartsWith("Plugin.") || !fileInfo.Name.EndsWith(".dll")) continue;

                try
                {

                    //通过反射解析插件
                    //获取程序集对象
                    var assemblyPlugin = Assembly.LoadFrom(fileInfo.FullName);
                    //判断程序集定义的类是否为插件类
                    foreach (var type in assemblyPlugin.GetTypes())
                    {
                        //判断当前类型是否派生自AbstractPlugin类
                        if (!typeof(AbstractPlugin).IsAssignableFrom(type)) continue;
                        //纪录当前插件的模块信息，并进行封装
                        var moduleInfo = new ModuleInfo();
                        //获取插件模块信息
                        GetModuleInfo(type, ref moduleInfo);
                        //把插件名称和模块信息存储到字典
                        pluginList.Add( moduleInfo);

                       

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"解析插件程序错误，程序集名称{fileInfo.Name},错误原因{ex},程序退出", "程序错误");
                    Application.Current?.Shutdown();
                    return;
                }
            }
        }

        /// <summary>
        /// 根据类型获取插件模块的信息
        /// </summary>
        /// <param name="type"></param>
        /// <param name="moduleInfo"></param>
        private static void GetModuleInfo(Type type, ref ModuleInfo moduleInfo)
        {
            //获取当前类上对应特性的名称
            var category = type.GetCustomAttributes(typeof(CategoryAttribute), true);
            var displayName = type.GetCustomAttributes(typeof(DisplayNameAttribute), true);
            var icon = type.GetCustomAttributes(typeof(DescriptionAttribute), true);
            //封装moduleInfo对象属性值
            moduleInfo.PluginCategory = ((CategoryAttribute)category[0]).Category;
            moduleInfo.PluginName = ((DisplayNameAttribute)displayName[0]).DisplayName;
            moduleInfo.Icon = ((DescriptionAttribute)icon[0]).Description;
            moduleInfo.PluginType = type;
        }
    }
}
