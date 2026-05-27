using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ToolsLib
{
    public class IniConfigHelper
    {
        #region API函数声明

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key,
    string val, string filePath);

        //需要调用GetPrivateProfileString的重载
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileString")]
        private static extern long GetPrivateProfileString(string section, string key,
            string def, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32", EntryPoint = "GetPrivateProfileString")]
        private static extern uint GetPrivateProfileStringA(string section, string key,
            string def, Byte[] retVal, int size, string filePath);

        #endregion

        #region 读取文件
        /// <summary>
        /// 根据节点和键读取数据
        /// </summary>
        /// <param name="secton">节点</param>
        /// <param name="key">键</param>
        /// <param name="defaultValue">默认值</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        [Description("根据节点和键读取数据")]
        public static string ReadIniData(string secton, string key, string defaultValue, string path)
        {
            if (File.Exists(path))
            {
                StringBuilder result = new StringBuilder();
                GetPrivateProfileString(secton, key, defaultValue, result, 1024, path);
                return result.ToString();
            }
            else
            {
                return string.Empty;
            }
        }


        #endregion

        #region 写入文件

        /// <summary>
        /// 根据节点和键写入数据
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        [Description("根据节点和键写入数据")]
        public static bool WriteIniData(string section, string key, string value, string filePath)
        {
            long result = WritePrivateProfileString(section, key, value, filePath);
            return result > 0 ? true : false;
        }

        #endregion

        #region 读取所有的节点

        /// <summary>
        /// 读取文件中所有节点
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        [Description("读取文件中所有节点")]
        public static List<string> ReadSecions(string path)
        {
            byte[] buffer = new byte[4096];//创建一个缓存
            List<string> result = new List<string>();
            uint length = GetPrivateProfileStringA(null, null, null, buffer, buffer.Length, path);
            int index = 0;
            for (int i = 0; i < length; i++)
            {
                if (buffer[i] == 0)//判断字节是否为0，0为分割符
                {
                    //将指定数组转成字符串
                    result.Add(Encoding.Default.GetString(buffer, index, i - index));

                    index = i + 1;
                }
            }

            return result;
        }

        #endregion

        #region 根据指定的节点读取所有的键

        /// <summary>
        /// 根据指定的节点读取所有的键
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        [Description("根据指定的节点读取所有的键")]
        public static List<string> ReadKeys(string section, string path)
        {
            byte[] buffer = new byte[4096];//创建一个缓存
            List<string> result = new List<string>();
            uint length = GetPrivateProfileStringA(section, null, null, buffer, buffer.Length, path);
            int index = 0;
            for (int i = 0; i < length; i++)
            {
                if (buffer[i] == 0)//判断字节是否为0，0为分割符
                {
                    //将指定数组转成字符串
                    result.Add(Encoding.Default.GetString(buffer, index, i - index));
                    index = i + 1;
                }
                
            }

            return result;
        }

        #endregion
    }
}
