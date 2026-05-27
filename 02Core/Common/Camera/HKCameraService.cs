using Base;
using HalconDotNet;
using Loger;
using MvCameraControl;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Common
{
    /**
     * 注意：这个类只处理8位灰度图，别的干不了
     * **/

    [Serializable]
    public class HKCameraService : CameraBase
    {
        #region 相机相关字段或者属性

        /// 创建相机设备集合对象

        public static List<IDeviceInfo> deviceInfoList = new List<IDeviceInfo>();
        private IDevice device;
        [JsonIgnore]
        private bool _IsLoadFrist = true;//第一次连接
        [JsonIgnore]
        private bool m_bGrabbing;//是否正在取图
        [JsonIgnore]
        IntPtr pTemp = IntPtr.Zero;
        [JsonIgnore]
        HImage image = new HImage();//读取到的halcon图像
        [JsonIgnore]
        AutoResetEvent autoReset = new AutoResetEvent(false);

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="deviceType"></param>

        public HKCameraService(DeviceType deviceType) : base(deviceType)
        {
            if (deviceType != DeviceType.海康相机)
                throw new Exception("HKCameraService为海康相机服务类");
        }

        /// <summary>JsonConvert反序列化时调用的构造 </summary>
        [JsonConstructor]
        public HKCameraService() : base(DeviceType.海康相机)
        {
        }


        #region 搜索相机的方法
        /// <summary>
        /// 搜索相机的方法
        /// </summary>
        /// <param name="cameras"></param>
        public static void SearchCameras(out List<string> cameras)
        {
            cameras = new List<string>();
            // 获取所有网口和USB接口的相机列表并存储到集合中
            int nRet = DeviceEnumerator.EnumDevices(DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice, out deviceInfoList);

            if (0 != nRet)
                return;

            foreach (var item in deviceInfoList)
            {
                string strUserDefinedName = "";

                if (item.TLayerType == DeviceTLayerType.MvGigEDevice)
                {
                    if (item.UserDefinedName != "")
                        cameras.Add("GIGE:" + item.UserDefinedName + item.SerialNumber);
                    else
                        cameras.Add("GIGE:" + item.ManufacturerName + item.ModelName + item.SerialNumber);
                }
                else if (item.TLayerType == DeviceTLayerType.MvUsbDevice)
                {
                    if (item.UserDefinedName != "")
                        cameras.Add("USB:" + item.UserDefinedName + item.SerialNumber);
                    else
                        cameras.Add("USB:" + item.ManufacturerName + item.ModelName + item.SerialNumber);
                }
            }
        }
        #endregion

        #region 连接相机的方法
        public override bool ConnectDev(string name)
        {
            if (m_BConnected) return true;
            try
            {
                // 创建设备
                device = DeviceFactory.CreateDevice(deviceInfoList.Find(c => name.Contains(c.SerialNumber)));
            }
            catch (Exception ex)
            {
                Logger.AddLog("Create Device fail!", eMsgType.Error, false);
                return false;
            }

            IEnumValue enumValue;


            int result = device.Open();
            if (result != MvError.MV_OK)
            {
                device.Dispose();
                Logger.AddLog("Open Device fail!", eMsgType.Error, false);
                return false;
            }
            //判断是否为gige设备
            if (device is IGigEDevice)
            {
                //转换为gigE设备 
                IGigEDevice gigEDevice = device as IGigEDevice;

                //探测网络最佳包大小(只对GigE相机有效) 
                int optionPacketSize;
                result = gigEDevice.GetOptimalPacketSize(out optionPacketSize);
                if (result != MvError.MV_OK)
                {
                    Logger.AddLog("Get Packet Size failed!", eMsgType.Error);
                    return false;
                }
                else
                {
                    result = device.Parameters.SetIntValue("GevSCPSPacketSize", (long)optionPacketSize);
                    if (result != MvError.MV_OK)
                    {
                        Logger.AddLog("Set Packet Size failed!", eMsgType.Error);
                        return false;
                    }
                }
            }

            device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
            device.Parameters.SetEnumValueByString("TriggerMode", "Off");

            Logger.AddLog("设备打开成功");

            // 获取曝光和增益参数
            IFloatValue floatValue;
            result = device.Parameters.GetFloatValue("ExposureTime", out floatValue);
            if (result != MvError.MV_OK)
            {
                Logger.AddLog("Get ExposureTime failed!", eMsgType.Error);
            }
            else
            {
                m_ExposeTime = (int)floatValue.CurValue;
            }

            result = device.Parameters.GetFloatValue("Gain", out floatValue);
            if (result != MvError.MV_OK)
            {
                Logger.AddLog("Get Gain failed!", eMsgType.Error);
            }
            else
            {
                m_Gain = (int)floatValue.CurValue;
            }

            //注册回调函数，从回调函数中处理图像
            device.StreamGrabber.FrameGrabedEvent += OnGrad;

            return true;
        }




        #endregion

        #region 断开海康相机
        public override bool DisConnectDev()
        {

            if (null == device) return false;

            int nRet;
            // ch:取流标志位清零 | en:Reset flow flag bit
            if (m_bGrabbing == true)
            {
                m_bGrabbing = false;
                // ch:停止采集 | en:Stop Grabbing
                nRet = device.StreamGrabber.StopGrabbing();
                //  m_hReceiveThread.Join();
                if (nRet != MvError.MV_OK)
                {
                    return false;
                }
            }
            device.Dispose();
            // ch: 反初始化SDK | en: Finalize SDK
            nRet = SDKSystem.Finalize();
            if (nRet == MvError.MV_OK)
            {
            }
            return true;
        }
        #endregion

        #region 设置曝光和增益
        public override bool SetExposureTime()
        {

            device.Parameters.SetEnumValue("ExposureAuto", 0);
            int nRet = device.Parameters.SetFloatValue("ExposureTime", float.Parse(m_ExposeTime + ""));
            if (nRet != MvError.MV_OK)
            {
                Logger.AddLog("Set Exposure Time Fail!");
            }
            return true;
        }

        public override bool SetGain()
        {
            device.Parameters.SetEnumValue("GainAuto", 0);
            int nRet = device.Parameters.SetFloatValue("Gain", float.Parse(m_Gain + ""));
            if (nRet != MvError.MV_OK)
            {
                Logger.AddLog("Set Gain Fail!");
            }
            return true;
        }


        #endregion

        #region 设置触发模式
        public override bool SetTrigger()
        {
            switch (m_tRIGGER)
            {

                case TRIGGER_MODE.软件触发:
                    // 开启相机的触发模式
                    device.Parameters.SetEnumValueByString("TriggerMode", "On");
                    device.Parameters.SetEnumValueByString("TriggerSource", "Software");
                    break;
                case TRIGGER_MODE.连续采集:
                    // 设置为连续触发模式
                    device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous");
                    device.Parameters.SetEnumValueByString("TriggerMode", "Off");
                    break;
                case TRIGGER_MODE.硬件触发:
                    // 开启相机的触发模式
                    device.Parameters.SetEnumValueByString("TriggerMode", "On");
                    device.Parameters.SetEnumValueByString("TriggerSource", "Line0");
                    break;
                default:
                    break;
            }
            _IsLoadFrist = true;
            return true;
        }
        #endregion

        #region 采集图像功能


        public override bool CaptureImage()
        {

            if (m_bGrabbing)
            {
                return true;
            }

            // ch:标志位置位true | en:Set position bit true
            m_bGrabbing = true;
            // m_hReceiveThread = new Thread(ReceiveThreadProcess);
            // m_hReceiveThread.Start();

            // ch:开始采集 | en:Start Grabbing
            int nRet = device.StreamGrabber.StartGrabbing();
            if (MvError.MV_OK != nRet)
            {
                m_bGrabbing = false;
                // m_hReceiveThread.Join();
                Logger.AddLog("启动采集失败", eMsgType.Error, false);
                return false;
            }
            else
            {

                return true;
            }

        }

        private void OnGrad(object? sender, FrameGrabbedEventArgs e)
        {
            if (e.FrameOut != null)
            {

                try
                {
                    m_Image = null;
                    //翻转图像
                    if (m_FlipType != FlipType.None)
                    {
                        // int FlipImage(IntPtr srcBuffer, ImageInfo srcImageInfo, IntPtr dstBuffer, ulong dstBufferSize, ImageFlipType flipType, out ImageInfo dstImageInfo);这个函数没软用，垃圾
                        int res = device.ImageProcess.FlipImage(e.FrameOut.Image, out IImage flipImage, (ImageFlipType)m_FlipType);
                        if (res != 0)
                        {
                            m_FlipType = FlipType.None;

                        }
                        else
                        {
                            image.GenImage1("byte", (int)e.FrameOut.Image.Width, (int)e.FrameOut.Image.Height, flipImage.PixelDataPtr);
                        }
                        flipImage.Dispose();
                    }
                    else
                    {
                        image.GenImage1("byte", (int)e.FrameOut.Image.Width, (int)e.FrameOut.Image.Height, e.FrameOut.Image.PixelDataPtr);
                    }
                    m_Image = image;

                    if (null != SmartWindow)
                    {
                        //显示图像到控件
                        HalconDisplay(SmartWindow, m_Image, e.FrameOut.Image.Height, e.FrameOut.Image.Width);
                    }
                    autoReset.Set();//采集到图像给信号

                    device.StreamGrabber.ClearImageBuffer();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return;
                }
                finally
                {
                    //ch: 释放图像缓存  | en: Release the image buffer

                    e.FrameOut.Dispose();
                }
            }
        }


        private void HalconDisplay(HSmartWindowControlWPF hWindow, HObject hobj, uint hHeight, uint hWidth)
        {
            // ch: 显示 || display
            try
            {
                if (_IsLoadFrist)
                {
                    HOperatorSet.SetPart(hWindow.HalconWindow, 0, 0, hHeight - 1, hWidth - 1);// ch: 使图像显示适应窗口大小 || en: Make the image adapt the window size
                    _IsLoadFrist = false;
                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
            if (hWindow == null)
            {
                return;
            }
            try
            {
                HOperatorSet.DispObj(hobj, hWindow.HalconWindow);
                if (!IsDisplayCross) return;
                // 添加中心十字线
                double centerX = hWidth / 2.0;
                double centerY = hHeight / 2.0;
                HOperatorSet.SetLineWidth(hWindow.HalconWindow, 1);//设置线条的宽度
                HOperatorSet.SetColor(hWindow.HalconWindow, "green"); // 设置颜色为绿色
                // 绘制竖直的线
                HOperatorSet.DispLine(hWindow.HalconWindow, 0, centerX, hHeight - 1, centerX);
                // 绘制水平的线
                HOperatorSet.DispLine(hWindow.HalconWindow, centerY, 0, centerY, hWidth - 1);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
            return;
        }

        ///// <summary>
        ///// 采集操作
        ///// </summary>
        ///// <param name="obj"></param>
        ///// <exception cref="NotImplementedException"></exception>
        //private void ReceiveThreadProcess()
        //{

        //    int nRet = MvError.MV_OK;
        //    IFrameOut stFrameOut;

        //    IntPtr pImageBuf = IntPtr.Zero;
        //    int nImageBufSize = 0;
        //    HObject Hobj = new HObject();
        //    IntPtr pTemp = IntPtr.Zero;


        //    while (m_bGrabbing)
        //    {
        //        nRet = device.StreamGrabber.GetImageBuffer(1000, out stFrameOut);
        //        if (MvError.MV_OK == nRet)
        //        {
        //            pTemp = stFrameOut.Image.PixelDataPtr;

        //            try
        //            {
        //                // 生成对应的Halcon图像对象
        //                HOperatorSet.GenImage1Extern(out Hobj, "byte", stFrameOut.Image.Width, stFrameOut.Image.Height, pTemp, IntPtr.Zero);
        //            }
        //            catch (System.Exception ex)
        //            {
        //                MessageBox.Show(ex.ToString());
        //                break;
        //            }
        //        }
        //        else
        //        {
        //            device.StreamGrabber.ClearImageBuffer();
        //            continue;
        //        }
        //        // 显示图像
        //        HalconDisplay(smartWindow, Hobj, stFrameOut.Image.Height, stFrameOut.Image.Width);


        //        device.StreamGrabber.ClearImageBuffer();
        //    }

        //    Debug.WriteLine("采集图像中.......");

        //}


        #endregion

        #region 采集一次
        public override bool CaptureOneImage()
        {

            // ch: 触发命令 || en: Trigger command
            //先Reset,不然他在连续采集的时候提前Set();导致读取的图像延时
            autoReset.Reset();
            int nRet = device.Parameters.SetCommandValue("TriggerSoftware");
            if (MvError.MV_OK != nRet)
            {
                return false;
            }
            else
            {
                var res = autoReset.WaitOne(1000);
                return res;

            }
        }


        //读取图像
        public override HObject ReadImage()
        {

            // ch: 触发命令 || en: Trigger command
            int nRet = device.Parameters.SetCommandValue("TriggerSoftware");
            if (MvError.MV_OK != nRet)
            {
                return null;
            }
            else
            {
                bool res = autoReset.WaitOne(1000);
                if (!res)
                {
                    return null;
                }
            }
            return image;
        }

        #endregion


        [OnDeserialized()] //反序列化之后
        internal void OnDeserializedMethod(StreamingContext context)
        {
            //搜索所有的设备
            DeviceEnumerator.EnumDevices(DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice, out deviceInfoList);
            //连接相机,并打开采集功能
            m_BConnected = ConnectDev(Name);
            if (m_BConnected)
            {
                //设置软触发
                m_tRIGGER = TRIGGER_MODE.软件触发;
                SetTrigger();
                CaptureImage();
            }


        }



    }
}
