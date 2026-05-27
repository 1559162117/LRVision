using AvalonDock;
using AvalonDock.Layout.Serialization;
using Base;
using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Vision.Start
{
    public class StartViewModel
    {

        // private Window mainWindow = Application.Current.MainWindow;

        public ICommand LoadedCommand { get; set; }

        public ICommand MainWindowClosingCommand { get; set; }
        public StartViewModel()
        {
            LoadedCommand = new BaseCommand(OnLoaded);
            MainWindowClosingCommand = new BaseCommand(OnMainWindowClosing);


        }

        //程序关闭，释放资源
        private void OnMainWindowClosing(object obj)
        {
            
           
            //先断开相机连接
            foreach (var item in Project.Ins.mCameraList)
            {
                if (item.m_BConnected)
                {
                    item.DisConnectDev();
                }

            }
        }

        private void OnLoaded(object obj)
        {

            Window mainWindow = Application.Current.MainWindow;
            mainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            mainWindow.WindowState = WindowState.Maximized;
            DockingManager dockingManager = (DockingManager)obj;
            XmlLayoutSerializer layoutSerializer = new XmlLayoutSerializer(dockingManager);
            layoutSerializer.Deserialize(FilePaths.DockLayout);

        }




    }
}
