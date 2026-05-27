using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public  class CommonMethods
    {
        /// <summary>
        /// UI同步操作
        /// </summary>
        /// <param name="action"></param>
        public static void UISync(Action action)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() => action?.Invoke());
        }

        /// <summary>
        /// UI异步操作
        /// </summary>
        /// <param name="action"></param>
        public static void UIAsync(Action action)
        {
            System.Windows.Application.Current.Dispatcher.BeginInvoke(action);
        }





    }
}
