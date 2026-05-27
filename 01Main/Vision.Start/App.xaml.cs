using Base;
using Common;
using DialogShow;
using DialogView;
using Loger;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using ToolsLib;

namespace Vision.Start
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {


        private StartView startView;
        protected override void OnStartup(StartupEventArgs e)
        {
            //【程序多开检测】
            Process process = Process.GetCurrentProcess();
            Process[] processCount = Process.GetProcessesByName(process.ProcessName);
            if (processCount.Length > 1)
            {
                MessageBox.Show("程序已打开");
                Environment.Exit(0);
            }
            //【获取全部插件】
            PluginService.InitPlugin();

            //【全局捕获异常】
            //UI异常抛出未被捕获
            Application.Current.DispatcherUnhandledException += Current_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDoShell_UnhandledException);

            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
            base.OnStartup(e);
            Logger.AddLog("程序启动");

            //【注册窗体】
            RegistryWindow();

            //【加载项目】
            LoadPro();
            //【MainView启动】
            System.Threading.Tasks.Task.Delay(2000).ContinueWith(_ =>
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    // 显示主窗口
                    var mainWindow = new StartView();
                    mainWindow.Show();


                }));
            });
        }
        /// <summary>将窗体信息注册 </summary>
        private void RegistryWindow()
        {
            DialogService.Ins.Register<ModifyNameView>("ModifyNameView");
            DialogService.Ins.Register<CameraConfigView>("CameraConfigView");
            _ = VarLinkViewModel.Ins;
        }

        /// <summary>
        /// 加载项目
        /// </summary>
        private void LoadPro()
        {
            try
            {
                // 序列化设置（保存类型信息）
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Auto
                };
                //【2】获取默认项目文件路径,并加载项目
                string path = IniConfigHelper.ReadIniData("Project", "defaultPath", "", FilePaths.SysConfig);

                if (!string.IsNullOrEmpty(path))
                {
                    string json = File.ReadAllText(path);
                    // Project.Ins = JsonConvert.DeserializeObject<Project>(json, settings);
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                //如果项目不存在，则创建一个项目
                if (Project.Ins == null)
                {
                    Project.CreateProject();
                }
            }

        }

        #region 异常事件处理
        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                if (e != null && e.Exception != null)
                {
                    Logger.GetExceptionMsg(e.Exception);
                }
            }
            catch { }
        }

        private void CurrentDoShell_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {

                Exception ex = null;
                if (e != null)
                    ex = e.ExceptionObject as Exception;
                if (ex != null)
                {
                    Logger.GetExceptionMsg(ex);
                }
            }
            catch (Exception) { }
        }

        private void Current_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                if (e != null && e.Exception != null)
                {
                    Logger.GetExceptionMsg(e.Exception);
                }
                e.Handled = true;
            }
            catch { }
        }


        #endregion

    }

}
