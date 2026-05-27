using Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 自定义保证插入顺序及泛型的字典对象
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    [Serializable]
    public class OrderedDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        // 存储数据
        private readonly Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
        // 存储顺序插入的key
        private readonly ObservableCollection<TKey> insertionOrder = new ObservableCollection<TKey>();



        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Add(TKey key, TValue value)
        {
            // 如果Key不存在则添加
            if (!dictionary.ContainsKey(key))
            {
                dictionary.Add(key, value);
                insertionOrder.Add(key);
            }
            else
            {
                // 如果键已经存在，则更新值
                dictionary[key] = value;
            }
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        public void Remove(TKey key)
        {
            dictionary.Remove(key);
            insertionOrder.Remove(key);
        }

        /// <summary>
        /// 移动子项的顺序
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="isAscending">true:上升,false:下降</param>
        public void MoveOrdered(TKey key, bool isAscending = true)
        {
            int index = insertionOrder.IndexOf(key);
            int count = insertionOrder.Count;
            if (count <= 1)
                return;
            if (isAscending && index == 0)
                return;
            if (!isAscending && (index == count - 1))
                return;
            TKey temp = insertionOrder[index];
            if (isAscending)
            {
                insertionOrder[index] = insertionOrder[index - 1];
                insertionOrder[index - 1] = temp;
            }
            else
            {
                insertionOrder[index] = insertionOrder[index + 1];
                insertionOrder[index + 1] = temp;
            }
        }


        /// <summary>
        /// 获取所有的键
        /// </summary>
        public ObservableCollection<TKey> Keys { get => insertionOrder; }

        /// <summary>
        /// 获取所有的值
        /// </summary>
        public List<TValue> Values
        {
            get
            {
                var list = new List<TValue>();
                foreach (var key in insertionOrder)
                {
                    list.Add(dictionary[key]);
                }

                return list;
            }
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ContainsKey(TKey key)
        {
            return dictionary.ContainsKey(key);
        }

        /// <summary>
        /// 值对象索引器
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public TValue this[TKey key]
        {
            get => dictionary[key];
            set
            {
                if (!dictionary.ContainsKey(key))
                {
                    return;
                }
                else
                {
                    dictionary[key] = value;
                }

            }
        }






        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            foreach (var key in insertionOrder)
            {
                yield return new KeyValuePair<TKey, TValue>(key, dictionary[key]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
