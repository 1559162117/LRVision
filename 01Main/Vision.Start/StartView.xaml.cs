using AvalonDock.Layout.Serialization;
using Common;
using System.IO;
using System.Windows;


namespace Vision.Start
{
    /// <summary>
    /// StartView.xaml 的交互逻辑
    /// </summary>
    public partial class StartView : Window
    {
        private StartViewModel vm = new StartViewModel();
        public StartView()
        {
            InitializeComponent();
            DataContext = vm;
            header.MouseDown += Header_MouseDown;
            Loaded += StartView_Loaded;
        }

        private void StartView_Loaded(object sender, RoutedEventArgs e)
        {
            if (File.Exists(FilePaths.DockLayout))
            {
                //反序列化并重新布局AvalonDock
                XmlLayoutSerializer serializer = new XmlLayoutSerializer(dockManager);
                serializer.Deserialize(FilePaths.DockLayout);
            }

        }

        private void Header_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            DragMove();
            e.Handled = true;

        }


    }
}
