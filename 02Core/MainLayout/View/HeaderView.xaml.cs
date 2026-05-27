using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MainLayout
{
    /// <summary>
    /// HeaderView.xaml 的交互逻辑
    /// </summary>
    public partial class HeaderView : UserControl
    {
        Window mainWindow = Application.Current.MainWindow;
        HeaderViewModel vm = new();

        public HeaderView()
        {
            InitializeComponent();
            this.Loaded += HeaderView_Loaded;
            this.btn_Close.Click += Btn_Close_Click;
            this.btn_MaxSize.Click += Btn_MaxSize_Click;
            this.btn_MiniSize.Click += Btn_MinSize_Click;
            this.DataContext = vm;
        }


        #region 窗体显示状态
        private void Btn_MinSize_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.WindowState = WindowState.Minimized;
        }

        private void Btn_MaxSize_Click(object sender, RoutedEventArgs e)
        {
            if (mainWindow.WindowState != WindowState.Maximized)
            {
                mainWindow.WindowState = WindowState.Maximized;
            }
            else
            {
                mainWindow.WindowState = WindowState.Normal;
            }
        }

        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            mainWindow.Close();
            

        }

        private void HeaderView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                logoIamge.Source = new BitmapImage(new Uri(FilePaths.Logo));
            }
            catch (Exception)
            {

            }
        }

        #endregion



    }
}
