using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            file.Click += File_Click;
            dir.Click += Dir_Click;
        }

        private void Dir_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog();
            dialog.Multiselect = false;
            var res = dialog.ShowDialog();
            if (res is bool b && b)
            {
               string name=dialog.FolderName;
                var files = Directory.GetFiles(name, "*.*", SearchOption.AllDirectories).Where(s => s.EndsWith(".jpg") || s.EndsWith(".png") || s.EndsWith(".bmp") || s.EndsWith(".jpg"));
                if (files.Any())
                {
                    var names = files.ToList();
                    
                }
            }

        }

        private void File_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "image|*.png;*.jpeg;*.bmp";
            openFileDialog.ShowDialog();
            var name = openFileDialog.FileName;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}