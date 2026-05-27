using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DialogShow
{

    /// <summary>
    /// 对话框服务实现
    /// </summary>
    public class DialogService
    {

        #region 单例
        private static DialogService uniqueInstance;

        // 定义一个标识确保线程同步
        private static readonly object locker = new object();


        private DialogService()
        {

        }

        /// <summary>
        /// 定义公有方法提供一个全局访问点,同时你也可以定义公有属性来提供全局访问点
        /// </summary>
        /// <returns></returns> 
        public static DialogService Ins
        {
            get
            {
                // 当第一个线程运行到这里时，此时会对locker对象 "加锁"，
                // 当第二个线程运行该方法时，首先检测到locker对象为"加锁"状态，该线程就会挂起等待第一个线程解锁
                // lock语句运行完之后（即线程运行完之后）会对该对象"解锁"
                // 双重锁定只需要一句判断就可以了


                if (uniqueInstance == null)
                {
                    lock (locker)
                    {
                        // 如果类的实例不存在则创建，否则直接返回
                        if (uniqueInstance == null)
                        {
                            uniqueInstance = new DialogService();
                        }
                    }
                }
                return uniqueInstance;

            }
        }




        #endregion

        private Hashtable _viewModelToViewMapping = new Hashtable();
        public void Register<TView>(string windowKey)
        {
            if (!_viewModelToViewMapping.ContainsKey(windowKey))
            {
                _viewModelToViewMapping.Add(windowKey, typeof(TView));
            }
        }


        public void ShowDialog(string viewName, Action<IDialogResult> callback = null)
        {
            ShowDialog(viewName, null, callback);
        }

        public void ShowDialog(string viewName, IDialogParameters parameters, Action<IDialogResult> callback = null)
        {

            if (!_viewModelToViewMapping.ContainsKey(viewName))
                throw new Exception($"窗体《{viewName}》没有注册或不存在");
            //通过反射获取窗口实例
            Window window = (Window)Activator.CreateInstance((Type)_viewModelToViewMapping[viewName]);
            if (window.DataContext == null)
            {
                //这里创建的窗体实例，需要在抛出异常之前关闭 
                window.Close();
                throw new Exception($"{viewName}:DataContext的对象为空");
            }
            if (window.DataContext is IDialogAware viewModel)
            {


                // 订阅关闭事件
                void RequestCloseHandler(IDialogResult result)
                {
                    viewModel.RequestClose -= RequestCloseHandler;
                    window.DialogResult = result.Result == ButtonResult.OK || result.Result == ButtonResult.Yes;
                    window.Close();
                    callback?.Invoke(result);
                }

                viewModel.RequestClose += RequestCloseHandler;

                // 打开对话框
                viewModel.OnDialogOpened(parameters ?? new DialogParameters());

                // 显示对话框
                window.Owner = Application.Current.MainWindow;
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                window.ShowDialog();
            }
            else
            {
                //这里创建的窗体实例，需要在抛出异常之前关闭 
                window.Close();
                throw new Exception($"{viewName}:DataContext的对象没有实现IDialogAware接口");
            }
        }
    }
}
