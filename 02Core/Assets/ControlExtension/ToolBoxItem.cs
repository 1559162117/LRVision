using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ToolsLib;

namespace Assets
{
    /// <summary>
    /// 插件工具显示控件
    /// </summary>
    public class ToolBoxItem : ContentControl
    {
        //
        public bool isPressed;

        static ToolBoxItem()
        {
            //能确保样式准确应用到对应的控件上
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ToolBoxItem), new FrameworkPropertyMetadata(typeof(ToolBoxItem)));
            
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (isPressed)
            {
                if (!(e.OriginalSource is TextBlock))
                {
                    isPressed = false;
                    return;
                }


                //获取工具名称
                //Parent控件为ToolBoxItem--->Grid(包含两个TextBlock))
               // var Sorce = e.Source;
               // var toolName = (e.OriginalSource as TextBlock).Text;
                Grid grid= WPFElementHelper.FindVisualParent<Grid>((UIElement)e.Source);
                TextBlock te = (TextBlock)grid.Children[1];


                //把名称传递给受拖拽对象
                DragDrop.DoDragDrop(this, te.Text, DragDropEffects.Copy);
                
            }
            isPressed = false;
            e.Handled = true;
        }

        //
        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                isPressed = true;
            }
            e.Handled = true;
        }


    }
}
