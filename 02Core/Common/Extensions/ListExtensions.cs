using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public static class ListExtensions
    {
        // 交换元素
        public static void Swap<T>(this List<T> list, int index1, int index2)
        {
            if (index1 < 0 || index1 >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index1));
            if (index2 < 0 || index2 >= list.Count)
                throw new ArgumentOutOfRangeException(nameof(index2));
            if (index1 == index2) return;

            (list[index1], list[index2]) = (list[index2], list[index1]);
        }

        // 交换并返回是否成功
        public static bool TrySwap<T>(this List<T> list, int index1, int index2)
        {
            if (index1 < 0 || index1 >= list.Count ||
                index2 < 0 || index2 >= list.Count ||
                index1 == index2)
                return false;

            (list[index1], list[index2]) = (list[index2], list[index1]);
            return true;
        }

        // 根据值交换第一个匹配项
        public static bool SwapByValue<T>(this List<T> list, T item1, T item2)
        {
            int index1 = list.IndexOf(item1);
            int index2 = list.IndexOf(item2);

            if (index1 == -1 || index2 == -1 || index1 == index2)
                return false;

            list.Swap(index1, index2);
            return true;
        }
    }
}
