using AvalonDock;
using AvalonDock.Layout.Serialization;
using Base;
using Common;
using DialogShow;
using EventMgrLib;
using Loger;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ToolsLib;

namespace MainLayout
{
    public class HeaderViewModel
    {
        #region Commands
        public ICommand SaveLayoutCommand { set; get; }

        public ICommand SavePropjectCommand { set; get; }
        public ICommand CreateProCommand { set; get; }
        public ICommand SaveAsPropjectCommand { set; get; }
        public ICommand OpenCameraConfigViewCommand { set; get; }
        #endregion


        public HeaderViewModel()
        {
            OpenCameraConfigViewCommand = new BaseCommand(OnOpenCameraConfigView);
            SaveLayoutCommand = new BaseCommand(OnSaveLayout);
            SavePropjectCommand = new BaseCommand(OnSavePropject);
            CreateProCommand = new BaseCommand(OnCreatePro);
            SaveAsPropjectCommand = new BaseCommand(OnSaveAsPropject);
        }

        //另存项目
        private void OnSaveAsPropject(object obj)
        {
            //先判断项目是否存在
            if (null == Project.Ins)
            {
                Project.CreateProject();
                return;
            }

            //打开文件保存路径
            SaveFileDialog saveFileDialog = new();
            saveFileDialog.Filter = "项目文件(*.pro)|*.pro";

            // 默认打开路径
            saveFileDialog.DefaultDirectory = FilePaths.DefaultProjectDir;
            bool? res = saveFileDialog.ShowDialog();
            if (res != null && res == true)
            {
                Project.Ins.SavePath = saveFileDialog.FileName;
                string name = saveFileDialog.FileName;
                try
                {
                    string josn = JsonConvert.SerializeObject(Project.Ins, new JsonSerializerSettings()
                    {
                        TypeNameHandling = TypeNameHandling.Auto
                    });
                    File.WriteAllText(saveFileDialog.FileName, josn);
                    Logger.AddLog($"[{saveFileDialog.SafeFileName}]项目已保存", eMsgType.Info, false);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }

        //创建项目
        private void OnCreatePro(object obj)
        {
            //先判断项目是否存在
            if (null == Project.Ins)
            {
                Project.CreateProject();
                return;
            }
            //提示是否保存
            if (MessageBox.Show("是否保存当前项目", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                //失败则退出
                if (!SavePro())
                {
                    return;
                }
            }
            //直接覆盖
            Project.CreateProject();
            Project.Ins.SavePath = "";
            //发布新建项目事件
           EventMgr.Ins.GetEvent<CreateProjectEvent>().Publish();
        }

        //打开相机配置界面
        private void OnOpenCameraConfigView(object obj)
        {
            DialogService.Ins.ShowDialog("CameraConfigView");
        }

        //保存项目
        private void OnSavePropject(object obj)
        {
            SavePro(); ;
        }

        /// <summary>
        /// 保存布局
        /// </summary>
        /// <param name="obj"></param>
        private void OnSaveLayout(object obj)
        {
            // 获取当前 AppDomain 中DockingManager实例
            Window window = Application.Current.MainWindow;
            DockingManager res = FindVisualChildren<DockingManager>(window).First();
            if (!File.Exists(FilePaths.DockLayout))
            {
                //不存在则创建文件
                FileStream stream = new(FilePaths.DockLayout, FileMode.CreateNew);

                stream.Close();
            }

            XmlLayoutSerializer xmlLayoutSerializer = new XmlLayoutSerializer(res);
            xmlLayoutSerializer.Serialize(FilePaths.DockLayout);
        }



        /// <summary>
        /// 获取当前可视化树中的所有子项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="parent"></param>
        /// <returns></returns>
        private IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
        {

            int count = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T match)
                {
                    yield return match;
                }
                // 递归查找子节点
                foreach (var descendant in FindVisualChildren<T>(child))
                {
                    yield return descendant;
                }
            }

        }


        /// <summary>保存项目 </summary>
        private bool SavePro()
        {

            if (string.IsNullOrEmpty(Project.Ins.SavePath))
            {
                //打开文件保存路径
                SaveFileDialog saveFileDialog = new();
                saveFileDialog.Filter = "项目文件(*.pro)|*.pro";

                // 默认打开路径
                saveFileDialog.DefaultDirectory = FilePaths.DefaultProjectDir;
                bool? res = saveFileDialog.ShowDialog();
                if (res != null && res == true)
                {
                    Project.Ins.SavePath = saveFileDialog.FileName;
                    string name = saveFileDialog.FileName;
                    try
                    {
                        string josn = JsonConvert.SerializeObject(Project.Ins, new JsonSerializerSettings()
                        {
                            TypeNameHandling = TypeNameHandling.Auto
                        });
                        File.WriteAllText(saveFileDialog.FileName, josn);
                        Logger.AddLog($"项目已保存", eMsgType.Info, false);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                        return false;
                    }
                }
            }
            else
            {
                try
                {
                    string josn = JsonConvert.SerializeObject(Project.Ins, new JsonSerializerSettings()
                    {
                        TypeNameHandling = TypeNameHandling.Auto
                    });
                    File.WriteAllText(Project.Ins.SavePath, josn);
                    Logger.AddLog($"项目已保存", eMsgType.Info, false);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return false;
                }
            }
            //配置下次打开的项目文件路径
            if (!string.IsNullOrEmpty(Project.Ins.SavePath) && File.Exists(Project.Ins.SavePath))
            {
                IniConfigHelper.WriteIniData("Project", "defaultPath", Project.Ins.SavePath, FilePaths.SysConfig);
                return true;
            }
            return false;
        }




    }
}
