using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static System.Net.Mime.MediaTypeNames;

namespace Assets
{
    public class SearchTextBox : TextBox
    {
        static SearchTextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SearchTextBox),
                new FrameworkPropertyMetadata(typeof(SearchTextBox)));
        }

        public SearchTextBox()
        {
           // Loaded += SearchTextBox_Loaded;
            TextChanged += SearchTextBox_TextChanged;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var clearButton = Template.FindName("ClearButton", this) as Button;
            if (clearButton != null)
            {
                clearButton.Visibility = string.IsNullOrEmpty(Text)
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            // 绑定清除按钮事件
            var clearButton = Template.FindName("ClearButton", this) as Button;
            if (clearButton != null)
            {
                clearButton.Click += (s, args) =>
                {
                    Text = string.Empty;
                    Focus();
                    OnCleared();
                };
            }

            // 绑定搜索图标按钮事件  
            var searchButton = this.Template.FindName("SearchButton", this) as Button;

           

            if (searchButton != null)
            {
                searchButton.Click += (s, args) =>
                {
                    if (SearchCommand != null && SearchCommand.CanExecute(SearchCommandParameter))
                    {
                        SearchCommand.Execute(SearchCommandParameter);
                    }
                    OnSearched();
                };
            }

            // 支持回车键触发搜索
            KeyDown += (s, args) =>
            {
                if (args.Key == Key.Enter)
                {
                    if (SearchCommand != null && SearchCommand.CanExecute(SearchCommandParameter))
                    {
                        SearchCommand.Execute(SearchCommandParameter);
                    }
                    OnSearched();
                    args.Handled = true;
                }
            };
        }

        // 搜索命令
        public static readonly DependencyProperty SearchCommandProperty =
            DependencyProperty.Register("SearchCommand", typeof(ICommand),
            typeof(SearchTextBox), new PropertyMetadata(null));

        public ICommand SearchCommand
        {
            get { return (ICommand)GetValue(SearchCommandProperty); }
            set { SetValue(SearchCommandProperty, value); }
        }

        // 搜索命令参数
        public static readonly DependencyProperty SearchCommandParameterProperty =
            DependencyProperty.Register("SearchCommandParameter", typeof(object),
            typeof(SearchTextBox), new PropertyMetadata(null));

        public object SearchCommandParameter
        {
            get { return GetValue(SearchCommandParameterProperty); }
            set { SetValue(SearchCommandParameterProperty, value); }
        }

        // 水印文本
        public static readonly DependencyProperty WatermarkProperty =
            DependencyProperty.Register("Watermark", typeof(string),
            typeof(SearchTextBox), new PropertyMetadata("搜索..."));

        public string Watermark
        {
            get { return (string)GetValue(WatermarkProperty); }
            set { SetValue(WatermarkProperty, value); }
        }

        // 搜索图标颜色
        public static readonly DependencyProperty SearchIconColorProperty =
            DependencyProperty.Register("SearchIconColor", typeof(Brush),
            typeof(SearchTextBox), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0x77, 0x77, 0x77))));

        public Brush SearchIconColor
        {
            get { return (Brush)GetValue(SearchIconColorProperty); }
            set { SetValue(SearchIconColorProperty, value); }
        }

        // 清除按钮颜色
        public static readonly DependencyProperty ClearIconColorProperty =
            DependencyProperty.Register("ClearIconColor", typeof(Brush),
            typeof(SearchTextBox), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0x66, 0x66, 0x66))));

        public Brush ClearIconColor
        {
            get { return (Brush)GetValue(ClearIconColorProperty); }
            set { SetValue(ClearIconColorProperty, value); }
        }

        // 搜索事件
        public static readonly RoutedEvent SearchedEvent =
            EventManager.RegisterRoutedEvent("Searched", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(SearchTextBox));

        public event RoutedEventHandler Searched
        {
            add { AddHandler(SearchedEvent, value); }
            remove { RemoveHandler(SearchedEvent, value); }
        }

        protected virtual void OnSearched()
        {
            RaiseEvent(new RoutedEventArgs(SearchedEvent));
        }

        // 清除事件
        public static readonly RoutedEvent ClearedEvent =
            EventManager.RegisterRoutedEvent("Cleared", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(SearchTextBox));

        public event RoutedEventHandler Cleared
        {
            add { AddHandler(ClearedEvent, value); }
            remove { RemoveHandler(ClearedEvent, value); }
        }

        protected virtual void OnCleared()
        {
            RaiseEvent(new RoutedEventArgs(ClearedEvent));
        }

    }
}
