using HalconDotNet;
using MvCameraControl;
using Newtonsoft.Json;


namespace Base
{
    /// <summary>
    /// 所有相机类的基类
    /// </summary>
    [Serializable]
    public class CameraBase : BaseNotifyPropertyChanged
    {


        private string _Name;
        /// <summary>
        /// 定义的设备名称
        /// </summary>
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }




        private DeviceType _DeviceType;
        /// <summary>
        /// 相机品牌
        /// </summary>
        public DeviceType m_DeviceType
        {
            get { return _DeviceType; }
            set { _DeviceType = value; }
        }




        private int _ExposeTime = 5000;
        /// <summary>
        /// 曝光(已实现实时参数修改)
        /// </summary>
        public int m_ExposeTime
        {
            get { return _ExposeTime; }
            set
            {
                Set(ref _ExposeTime, value, () =>
                {
                    if (m_BConnected)
                    {
                        SetExposureTime();
                    }
                });
            }
        }

        private FlipType _FlipType;
        /// <summary>图像反转类型</summary>
        public FlipType m_FlipType
        {
            get { return _FlipType; }
            set { _FlipType = value;OnPropertyChanged(); }
        }




        private int _Gain = 1;
        /// <summary>
        /// 增益(已实现实时参数修改)
        /// </summary>
        public int m_Gain
        {
            get { return _Gain; }
            set
            {
                Set(ref _Gain, value, () =>
                {
                    if (m_BConnected)
                    {
                        SetGain();
                    }
                });
            }
        }


        private TRIGGER_MODE _tRIGGER;
        /// <summary>
        /// 触发模式
        /// </summary>
        public TRIGGER_MODE m_tRIGGER
        {
            get { return _tRIGGER; }
            set { _tRIGGER = value; OnPropertyChanged(); }
        }


        [JsonIgnore]
        private HImage _Image = new HImage();


        /// 采集的图像
        [JsonIgnore]
        public HImage m_Image
        {
            get { return _Image; }
            set { _Image = value; OnPropertyChanged(); }
        }


        private int _ImgWidth;
        /// <summary>
        /// 图像的宽度
        /// </summary>
        public int m_ImgWidth
        {
            get { return _ImgWidth; }
            set { _ImgWidth = value; }
        }

        private int _ImgHeight;

        /// <summary>
        /// 图像的高度
        /// </summary>
        public int m_ImgHeight
        {
            get { return _ImgHeight; }
            set { _ImgHeight = value; }
        }

        [JsonIgnore]
        private bool _bConnected = false;

        /// 设备连接状态
        [JsonIgnore]
        public bool m_BConnected
        {
            get { return _bConnected; }
            set { _bConnected = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="deviceType">初始化时指定设备类型</param>
        public CameraBase(DeviceType deviceType)
        {
            _DeviceType = deviceType; // 设备品牌
        }


        [JsonIgnore]
        private HSmartWindowControlWPF smartWindow;

        /// 显示图像的控件,连续采集时用
        [JsonIgnore]

        public HSmartWindowControlWPF SmartWindow
        {
            get => smartWindow;
            set { smartWindow = value; }
        }



        /// 是否显示十字线

        public bool IsDisplayCross { set; get; }



        #region 相机基本操作
        #region 核心虚方法
        /// <summary>
        /// 建立设备连接
        /// </summary>
        public virtual bool ConnectDev(string serialNumber) { return false; }

        /// <summary>
        /// 断开设备连接
        /// </summary>
        public virtual bool DisConnectDev() { return false; }

        /// <summary>
        /// 设置触发模式
        /// </summary>
        public virtual bool SetTrigger() { return true; }

        /// <summary>
        /// 设置曝光时间
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual bool SetExposureTime() { return true; }

        /// <summary>
        /// 设置增益
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual bool SetGain() { return true; }

        /// <summary>
        /// 获取参数
        /// </summary>
        public virtual void GetSetting() { }

        /// <summary>
        /// 设置参数
        /// </summary>
        public virtual void SetSetting() { }

        /// <summary>
        /// 开始采集
        /// </summary>
        /// <returns></returns>
        public virtual bool CaptureImage() { return true; }
        /// <summary>
        /// 单次取图
        /// </summary>
        /// <param name="hSmartWindow"></param>
        /// <returns></returns>
        public virtual bool CaptureOneImage() { return true; }


        /// <summary>
        /// 读取图像
        /// </summary>
        /// <returns></returns>
        public virtual HObject ReadImage() { return null; }


        #endregion
        #endregion
    }


    /// <summary>
    /// 设备类型
    /// </summary>
    public enum DeviceType
    {
        NONE,
        海康相机,
        大华相机,
    }

    /// <summary>
    /// 触发模式
    /// </summary>
    public enum TRIGGER_MODE
    {

        软件触发,
        连续采集,
        硬件触发,
    }

    /// <summary>图像翻转类型</summary>
    public enum FlipType
    {
        /// <summary>不翻转</summary>
        None,
        /// <summary>垂直翻转 </summary>
        Vertical,
        /// <summary>水平翻转</summary>
        Horizontal

    }
}
