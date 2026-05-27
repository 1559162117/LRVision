using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    /// <summary>
    /// 相机信息结构体
    /// </summary>
    public struct CamInfo
    {
        /// <summary>
        /// 相机品牌
        /// </summary>
        private DeviceType _DeviceType;

        public DeviceType m_DeviceType
        {
            get { return _DeviceType; }
            set { _DeviceType = value; }
        }






        private string _Name;
        /// <summary>
        /// 定义的设备名称
        /// </summary>
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }




        /// <summary>
        /// 连接状态
        /// </summary>
        private bool _BConnected;

        public bool m_BConnected
        {
            get { return _BConnected; }
            set { _BConnected = value; }
        }
    }
}
