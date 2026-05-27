
using Assets;
using Base;
using Common;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace MainLayout
{
    /// <summary>
    /// VisionKitView.xaml 的交互逻辑
    /// </summary>
    public partial class VisionKitView : UserControl
    {

        #region 给窗体添加依赖属性



        public DisplayView DispView
        {
            get { return (DisplayView)GetValue(DispViewProperty); }
            set { SetValue(DispViewProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DispView.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DispViewProperty =
            DependencyProperty.Register("DispView", typeof(DisplayView), typeof(VisionKitView), new PropertyMetadata(null));

        public FlowEditorView FlowEView
        {
            get { return (FlowEditorView)GetValue(FlowEViewProperty); }
            set { SetValue(FlowEViewProperty, value); }
        }
        public static readonly DependencyProperty FlowEViewProperty =
        DependencyProperty.Register("FlowEView", typeof(FlowEditorView), typeof(VisionKitView), new PropertyMetadata(null));

        #endregion
        public VisionKitView()
        {
            InitializeComponent();
          
            Loaded += VisionKitView_Loaded;


        }

        private void VisionKitView_Loaded(object sender, RoutedEventArgs e)
        {
            this.DataContext = new VisionKitViewModel(DispView, FlowEView);
            //创建视觉工具箱
            CreateToolKit();
            /* 这里必须去掉，AvalonDock加载时会导致事件加载多次**/
            Loaded -= VisionKitView_Loaded;
        }

        private void CreateToolKit()
        {
            //判断是否存在插件
            if (PluginService.pluginList.Count() <= 0)
                return;
            //将不同的插件进行分组

            //将初始化后的插件转换为一个ToolBox和ToolBoxItem
            var toolMapping = new Dictionary<string, List<ModuleInfo>>();
            //遍历字典
            foreach (var item in PluginService.pluginList)
            {
                // 获取类别名称
                var toolKitName = item.PluginCategory;
                if (!toolMapping.ContainsKey(toolKitName))
                    toolMapping.Add(toolKitName, new List<ModuleInfo> { item });
                else
                    toolMapping[toolKitName].Add(item);
            }
            //将数据转为UI界面
            CreateToolKitUI(toolMapping);
        }

        /// <summary>
        /// 根据初始化后的数据生成UI
        /// </summary>
        /// <param name="toolMapping"></param>
        private void CreateToolKitUI(Dictionary<string, List<ModuleInfo>> toolMapping)
        {
            //判断是否存在插件
            if (toolMapping.Count() <= 0)
                return;
            foreach (var item in toolMapping)
            {
                var expander = new Expander();
                expander.Style = (Style)FindResource("ExpanderStyle");
                expander.Content = CreateContent(item.Value);

                StackPanel stackPanel = new StackPanel();
                stackPanel.Orientation = Orientation.Horizontal;

                TextBlock iconTextBlock = new TextBlock();
                iconTextBlock.Text = "\ue634"; // Unicode 字符对应的图标
                iconTextBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#78AFFF"));
                iconTextBlock.FontSize = 14;
                iconTextBlock.FontFamily = (FontFamily)FindResource("iconfont");
                iconTextBlock.Margin = new Thickness(10, 3, 25, 0);

                TextBlock headerTextBlock = new TextBlock();
                headerTextBlock.Text = item.Key;
                headerTextBlock.FontSize = 12;
                headerTextBlock.FontFamily = new FontFamily("Microsoft YaHei");

                stackPanel.Children.Add(iconTextBlock);
                stackPanel.Children.Add(headerTextBlock);
                // 设置表头
                expander.Header = stackPanel;
                // 把折叠控件放到容器中
                toolKitContainer.Children.Add(expander);
            }
        }

        /// <summary>
        /// 根据当前菜单的名称动态创建菜单项
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private WrapPanel CreateContent(List<ModuleInfo> value)
        {
            // 创建一个
            var toolBox = new WrapPanel();
            toolBox.Orientation = Orientation.Horizontal;

            toolBox.HorizontalAlignment = HorizontalAlignment.Left;
            foreach (var item in value)
            {
                // 创建工具选项对象
                var toolItem = new ToolBoxItem();
                var grid = new Grid();
                toolItem.Width = 55;
                toolItem.Height = 55;
                toolItem.Margin = new Thickness(5, 5, 0, 0);
                // grid.Margin = new Thickness(20, 0, 0, 0);

                //添加两行
                var row1 = new RowDefinition();
                row1.Height = new GridLength(20);
                var row2 = new RowDefinition();
                row2.Height = GridLength.Auto;
                grid.RowDefinitions.Add(row1);
                grid.RowDefinitions.Add(row2);

                //第一行添加图标
                var textBlock1 = new TextBlock();
                textBlock1.FontFamily = (FontFamily)FindResource("iconfont");
                textBlock1.Foreground = new SolidColorBrush(Color.FromRgb(150, 194, 186));
                textBlock1.Text = item.Icon; // 图标的 Unicode 字符
                textBlock1.FontSize = 20;

                textBlock1.HorizontalAlignment = HorizontalAlignment.Center;
                textBlock1.VerticalAlignment = VerticalAlignment.Center;

                var textBlock2 = new TextBlock();
                textBlock2.Text = item.PluginName;
                textBlock2.FontSize = 12;
                textBlock2.TextWrapping = TextWrapping.Wrap;
                //textBlock2.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#979596")); // 使用正确的颜色
                textBlock2.HorizontalAlignment = HorizontalAlignment.Center;
                textBlock2.VerticalAlignment = VerticalAlignment.Center;
                textBlock2.TextAlignment = TextAlignment.Center;
                textBlock2.FontFamily = new FontFamily("Microsoft YaHei");

                Grid.SetRow(textBlock2, 1);
                Grid.SetRow(textBlock1, 0);
                // 设置第二列
                grid.Children.Add(textBlock1);
                grid.Children.Add(textBlock2);
                toolItem.Content = grid;

                // 添加选项
                toolBox.Children.Add(toolItem);
            }

            return toolBox;
        }




    }
}
