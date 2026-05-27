using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ToolsLib;

namespace Assets
{
    public class DoubleClickListBox : ListBox
    {

        static DoubleClickListBox()
        {
           //  DefaultStyleKeyProperty.OverrideMetadata(typeof(DoubleClickListBox),  new FrameworkPropertyMetadata(typeof(DoubleClickListBox)));

           
        }

        protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseDown(e);
            e.Handled = true;
            /** 以下是处理右键菜单的代码，然而流程名称并不能修改**************

            if (null == this.SelectedItem)
            {
                this.ContextMenu.Visibility = Visibility.Collapsed;
                return;
            }
          
            if (e.ChangedButton==MouseButton.Right&& this.ContextMenu!=null)
            {
                FrameworkElement originalSource = (FrameworkElement)e.OriginalSource;
                var res = originalSource.TemplatedParent;
                object content;

                //只有在点击子项时才处理
                if (res is ContentPresenter contentPresenter)
                {
                    content = contentPresenter.Content;
                }
                else if (res is ContentControl contentControl)
                {
                    content = contentControl.Content;
                }
                else
                {
                    this.ContextMenu.Visibility = Visibility.Collapsed;
                    return;
                }
                if (content.Equals(this.SelectedItem))
                {
                    this.ContextMenu.Visibility = Visibility.Visible;
                }
                else
                {
                    this.ContextMenu.Visibility = Visibility.Collapsed;
                }
            }
            **/
        }

      

        protected override void OnPreviewMouseDoubleClick(MouseButtonEventArgs e)
        {
            base.OnPreviewMouseDoubleClick(e);
            if (null == e.OriginalSource)
                return;
            if (this.Items.Count <= 0)
                return;

            //获取ListBoxItem
            Point pt = e.GetPosition(this);
            HitTestResult result = VisualTreeHelper.HitTest(this, pt);
            if (result == null)
                return;
            ListBoxItem selectedItem = WPFElementHelper.FindVisualParent<ListBoxItem>( result.VisualHit );
            if (null!=selectedItem)
            {
                this.SelectedValue = selectedItem.Content;
            }
        }
    }


}
