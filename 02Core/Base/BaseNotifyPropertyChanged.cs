using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    public class BaseNotifyPropertyChanged : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 属性改变时调用
        /// </summary>
        /// <param name="propertyName"></param>
        public void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PropertyChanged != null)
                PropertyChanged.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 设置属性值时调用(属性改变时调用，不改变值时直接返回)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field">属性对应字段</param>
        /// <param name="value">设定值</param>
        /// <param name="action">属性变化时同步调用的委托</param>
        /// <param name="propName">属性名称</param>
        public void Set<T>(ref T field, T value, Action action = null, [CallerMemberName] string propName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;
            OnPropertyChanged(propName);
            action?.Invoke();
        }

    }
}
