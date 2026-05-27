using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Assets
{
    public class CameraDataGrid : DataGrid
    {
        /// <summary>
        /// 是否正在刷新
        /// </summary>
        bool flag = false;

        public static int Row = 0;

        protected override void OnLoadingRow(DataGridRowEventArgs e)
        {
            base.OnLoadingRow(e);
            DataGridHelper.SetRowIndex(e.Row, e.Row.GetIndex() + 1);
            Row = e.Row.GetIndex();
        }

        protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            if (!flag)
            {
                flag = true;
                Items.Refresh();
                flag = false;
            }
        }
    }

    public class DataGridHelper
    {
        public static readonly DependencyProperty RowIndexPropery;
        static DataGridHelper()
        {
            RowIndexPropery = DependencyProperty.RegisterAttached("RowIndex", typeof(int), typeof(DataGridHelper));
        }

        public static int GetRowIndex(DependencyObject obj)
        {
            return (int)obj.GetValue(RowIndexPropery);
        }

        public static void SetRowIndex(DependencyObject obj, int value)
        {
            obj.SetValue(RowIndexPropery, value);
        }
    }

}
