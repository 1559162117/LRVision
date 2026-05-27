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
using System.Windows.Threading;

namespace Assets
{
    /// <summary>
    /// NumericTextBox.xaml 的交互逻辑
    /// </summary>
    public partial class NumericTextBox : UserControl
    {
        /// <summary>
        /// 定义4个定时器
        /// </summary>
        DispatcherTimer Timer1 = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(1000), IsEnabled = false };
        DispatcherTimer Timer2 = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(1000), IsEnabled = false };
        DispatcherTimer Timer3 = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(1000), IsEnabled = false };
        DispatcherTimer Timer4 = new DispatcherTimer() { Interval = TimeSpan.FromMilliseconds(1000), IsEnabled = false };

        #region 列表名称

        //列表名称
        public string numHeadName
        {
            get { return (string)this.GetValue(numNameProperty); }
            set { this.SetValue(numNameProperty, value); }
        }

        public static readonly DependencyProperty numNameProperty =
            DependencyProperty.Register("numHeadName", typeof(string), typeof(NumericTextBox), new PropertyMetadata(default(string)));

        #endregion

        #region 最小值

        public int minValue
        {
            get { return (int)this.GetValue(minValueProperty); }
            set { this.SetValue(minValueProperty, value); }
        }

        public static readonly DependencyProperty minValueProperty =
            DependencyProperty.Register("minValue", typeof(int), typeof(NumericTextBox), new PropertyMetadata(default(int)));

        #endregion

        #region 最大值

        public int maxValue
        {
            get { return (int)this.GetValue(maxValueProperty); }
            set { this.SetValue(maxValueProperty, value); }
        }

        public static readonly DependencyProperty maxValueProperty =
            DependencyProperty.Register("maxValue", typeof(int), typeof(NumericTextBox), new PropertyMetadata(default(int)));

        #endregion

        #region 区间值

        public int midValue
        {
            get { return (int)this.GetValue(midValueProperty); }
            set { this.SetValue(midValueProperty, value); }
        }

        public static readonly DependencyProperty midValueProperty =
            DependencyProperty.Register("midValue", typeof(int), typeof(NumericTextBox), new PropertyMetadata(default(int)));

        #endregion

        #region 控件值

        /// <summary>
        /// 控件值
        /// </summary>
        public int ControlValue
        {
            get { return (int)GetValue(ControlValueContent); }
            set { SetValue(ControlValueContent, value); }
        }

        public static readonly DependencyProperty ControlValueContent =
           DependencyProperty.Register("ControlValue", typeof(int), typeof(NumericTextBox), new PropertyMetadata(default(int)));

        #endregion

        #region 路由事件

        public static readonly RoutedEvent ValueEvent = EventManager.RegisterRoutedEvent("TextValueEvent",
           RoutingStrategy.Bubble, typeof(EventHandler<RoutedEventArgs>), typeof(NumericTextBox));

        public event RoutedEventHandler TextValueEvent
        {
            add { AddHandler(ValueEvent, value); }
            remove { RemoveHandler(ValueEvent, value); }
        }

        #endregion

        public NumericTextBox()
        {
            InitializeComponent();
            Timer1.Tick += Timer1_Tick;
            Timer2.Tick += Timer2_Tick;
            Timer3.Tick += Timer3_Tick;
            Timer4.Tick += Timer4_Tick;

            btn_Add.AddHandler(System.Windows.Controls.Button.MouseLeftButtonDownEvent, new MouseButtonEventHandler(this.btn_Add_MouseLeftButtonDown), true);
            btn_Add.AddHandler(System.Windows.Controls.Button.MouseLeftButtonUpEvent, new MouseButtonEventHandler(this.btn_Add_MouseLeftButtonUp), true);
            btn_Reduce.AddHandler(System.Windows.Controls.Button.MouseLeftButtonDownEvent, new MouseButtonEventHandler(this.btn_Reduce_MouseLeftButtonDown), true);
            btn_Reduce.AddHandler(System.Windows.Controls.Button.MouseLeftButtonUpEvent, new MouseButtonEventHandler(this.btn_Reduce_MouseLeftButtonUp), true);
        }

        private void btn_Add_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ControlValue >= maxValue)
            {
                ControlValue = maxValue;
            }
            else
            {
                ControlValue = ControlValue + midValue;
            }

            Timer1.Interval = TimeSpan.FromMilliseconds(2000);
            Timer1.IsEnabled = true;
        }

        private void btn_Add_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Timer1.IsEnabled = false;
            Timer2.IsEnabled = false;
        }

        private void btn_Reduce_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ControlValue <= minValue)
            {
                ControlValue = minValue;
            }
            else
            {
                ControlValue = ControlValue - midValue;
            }
            Timer3.Interval = TimeSpan.FromMilliseconds(2000);
            Timer3.IsEnabled = true;
        }

        private void btn_Reduce_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Timer3.IsEnabled = false;
            Timer4.IsEnabled = false;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            Timer2.Interval = TimeSpan.FromMilliseconds(50);
            Timer2.IsEnabled = true;
            Timer1.IsEnabled = false;
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if (ControlValue >= maxValue)
            {
                ControlValue = maxValue;
            }
            else
            {
                ControlValue = ControlValue + midValue;
            }
        }

        private void Timer3_Tick(object sender, EventArgs e)
        {
            Timer4.Interval = TimeSpan.FromMilliseconds(50);
            Timer4.IsEnabled = true;
            Timer3.IsEnabled = false;
        }

        private void Timer4_Tick(object sender, EventArgs e)
        {
            if (ControlValue <= minValue)
            {
                ControlValue = minValue;
            }
            else
            {
                ControlValue = ControlValue - midValue;
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RoutedEventArgs args = new RoutedEventArgs(ValueEvent, ControlValue);
            this.RaiseEvent(args);
        }
    }
}
