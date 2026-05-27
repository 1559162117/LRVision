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
using System.Windows.Shapes;

namespace DialogView
{
    /// <summary>
    /// ModifyNameView.xaml 的交互逻辑
    /// </summary>
    public partial class ModifyNameView : Window
    {
        public ModifyNameView()
        {
            InitializeComponent();
            this.DataContext = new ModifyNameViewModel();
            border.MouseDown += MouseDown_Click;
        }

        private void MouseDown_Click(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
            e.Handled = true;
        }

    }
}
