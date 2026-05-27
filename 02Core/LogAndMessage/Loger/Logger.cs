
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace Loger
{
    public class Logger
    {
        public static  ConcurrentQueue<LogModel> LogInfos = new ConcurrentQueue<LogModel>();
        private static NLog.Logger InfoLogger = LogManager.GetLogger("infofile");
        private static NLog.Logger ErrorLogger = LogManager.GetLogger("errorfile");

        #region Method

        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="message">日志信息</param>
        /// <param name="msgType">日志类型</param>
        /// <param name="isQuickMode">快速模式，默认true</param>
        public static void AddLog(string message, eMsgType msgType = eMsgType.Info, bool isQuickMode = true)
        {
            if (string.IsNullOrEmpty(message))
                return;
            switch (msgType)
            {
                case eMsgType.Success:
                    InfoLogger.Info(message);//将信息写入日志文件
                    break;
                case eMsgType.Info:
                    InfoLogger.Info(message);
                    break;
                case eMsgType.Warn:
                    InfoLogger.Warn(message);
                    break;
                case eMsgType.Error:
                    InfoLogger.Error(message);
                    break;
                case eMsgType.Alarm:
                    InfoLogger.Error(message);
                    break;
            }
            if (isQuickMode)//是否为快速模式，则不显示日志
                return;
            else
                AddDisplayLog(message, msgType);
        }

        private static void AddDisplayLog(string message, eMsgType msgType = eMsgType.Info)
        {
            LogModel logModel = new LogModel()
            {
                Content = message,
                LogColor = Brushes.Lime,
                CreateTime = DateTime.Now,
                LogType = msgType
            };
            LogInfos.Enqueue(logModel);
        }

        /// <summary>
        /// 生成自定义异常消息并打印日志和弹窗警告
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="backStr">备用异常消息：当ex为null时有效</param>
        public static void GetExceptionMsg( Exception ex,  string backStr = "", bool ShowDialog = true  )
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("*************程序异常！请截图保存并反馈至软件工程师*************");
            sb.AppendLine("[time]:" + DateTime.Now.ToString());
            if (ex != null)
            {
                sb.AppendLine("[Type]:" + ex.GetType().Name);
                sb.AppendLine("[Message]:" + ex.Message);
                sb.AppendLine("[StackTrace]:" + ex.StackTrace);
                sb.AppendLine("[Source]:" + ex.Source);
                if (ex.GetType().Name == "Win32Exception")
                {
                    sb.AppendLine(
                        "***************************************************************"
                    );
                    ErrorLogger.Fatal(sb.ToString());
                    return; //排除掉Win32Exception的异常报错（传递给系统调用的数据区域太小）
                }
            }
            else
            {
                sb.AppendLine("【未处理异常】：" + backStr);
            }
            sb.AppendLine("****************************************************************");
            ErrorLogger.Fatal(sb.ToString());
            if (ShowDialog == true)
            {
                //公有方法同步UI线程执行。显示异常信息
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show(sb.ToString(), "异常信息");
                });
            }
        }
        #endregion




    }
}
