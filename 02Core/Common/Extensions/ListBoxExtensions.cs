using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Common
{
    public static class ListBoxExtensions
    {
        // 向上移动选中项
        public static void MoveSelectedUp(this ListBox listBox)
        {
            if (listBox.SelectedIndex > 0)
            {
                var index = listBox.SelectedIndex;
                var item = listBox.SelectedItem;

                listBox.Items.RemoveAt(index);
                listBox.Items.Insert(index - 1, item);
                listBox.SelectedIndex = index - 1;
            }
        }

        // 向下移动选中项
        public static void MoveSelectedDown(this ListBox listBox)
        {
            if (listBox.SelectedIndex < listBox.Items.Count - 1 && listBox.SelectedIndex != -1)
            {
                var index = listBox.SelectedIndex;
                var item = listBox.SelectedItem;

                listBox.Items.RemoveAt(index);
                listBox.Items.Insert(index + 1, item);
                listBox.SelectedIndex = index + 1;
            }
        }

        // 移动到顶部
        public static void MoveToTop(this ListBox listBox)
        {
            if (listBox.SelectedIndex > 0)
            {
                var item = listBox.SelectedItem;
                listBox.Items.RemoveAt(listBox.SelectedIndex);
                listBox.Items.Insert(0, item);
                listBox.SelectedIndex = 0;
            }
        }

        // 移动到底部
        public static void MoveToBottom(this ListBox listBox)
        {
            if (listBox.SelectedIndex < listBox.Items.Count - 1 && listBox.SelectedIndex != -1)
            {
                var item = listBox.SelectedItem;
                listBox.Items.RemoveAt(listBox.SelectedIndex);
                listBox.Items.Add(item);
                listBox.SelectedIndex = listBox.Items.Count - 1;
            }
        }
    }
}
