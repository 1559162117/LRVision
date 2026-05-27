using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DialogView
{
    /// <summary>
    /// CameraConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class CameraConfigView : Window
    {


       
        public CameraConfigView()
        {
            InitializeComponent();
            this.DataContext = new CameraConfigViewModel();
            Border.MouseLeftButtonDown += Border_MouseLeftButtonDown;
            btnNomarl.Click += BtnNomarl_Click;
        }

        private void BtnNomarl_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState=WindowState.Normal;
            }
            else
            {
                this.WindowState = WindowState.Maximized;
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
            e.Handled = true;
        }

        private void BnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }


   
}
