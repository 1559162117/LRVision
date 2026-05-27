using Base;
using Common;
using DialogShow;
using HalconDotNet;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ToolsLib;

namespace DialogView
{
    public class CameraConfigViewModel : BaseNotifyPropertyChanged, IDialogAware
    {
        #region fields

        private CamInfo cameraInfo;
        private HSmartWindowControlWPF hSmart;

        #endregion


        #region Property

        /// <summary>
        /// 存储相机名称列表
        /// </summary>
        public ObservableCollection<string> CameraNames { set; get; } = new ObservableCollection<string>();
        /// <summary>
        /// 存储相机信息列表
        /// </summary>
        public ObservableCollection<CameraBase> DgvList { set; get; } = new ObservableCollection<CameraBase>();

        //private HObject himge;

        //public HObject HImage
        //{
        //    get { return himge; }
        //    set { himge = value; OnPropertyChanged(); }
        //}


        private int DgvListIndex_;

        public int DgvListIndex
        {
            get { return DgvListIndex_; }
            set { DgvListIndex_ = value; OnPropertyChanged(); }
        }


        private int CameraNamesIndex_;



        public int CameraNamesIndex
        {
            get { return CameraNamesIndex_; }
            set { CameraNamesIndex_ = value; OnPropertyChanged(); }
        }

        #endregion


        #region Command
        public ICommand SearchCameraCommand { get; set; }//搜索相机
        public ICommand AddCameraCommand { get; set; }//添加相机
        public ICommand DelCommand { get; set; }//删除相机
        public ICommand DelAllCommand { get; set; }//删除所有相机
        public ICommand ConnectCommand { get; set; }//连接相机
        public ICommand DisConnectCommand { get; set; }//断开相机
        public ICommand CaptrueContinueCommand { get; set; }//开始采集
        public ICommand LoadedCommand { get; set; }
        public ICommand CloseWindowCommand { get; set; } //关闭窗体
        public ICommand DisplayCrossCommand { get; set; }//是否显示十字线

        public ICommand SaveCameraCommand { set; get; }//保存配置数据
                                                       // public ICommand TriggerModelChanged { get; set; }
        public ICommand SelectionChangedCommand { get; set; }//相机选项改变命令

        public ICommand ClosingCommand { get; set; }//关闭窗体释放资源


        #endregion


        public CameraConfigViewModel()
        {
            // 创建一个CameraInfo对象
            cameraInfo = new CamInfo();
            // 初始化表格数据
            InitializeDeviceData();
            SearchCameraCommand = new BaseCommand(SearchAction);
            AddCameraCommand = new BaseCommand(AddCameraAction);
            DelCommand = new BaseCommand(DelAction);
            DelAllCommand = new BaseCommand(DelAllAction);
            ConnectCommand = new BaseCommand(ConnectAction);
            DisConnectCommand = new BaseCommand(DisConnectAction);
            CaptrueContinueCommand = new BaseCommand(CaptrueContinueAction);
            CloseWindowCommand = new BaseCommand(CloseWindowAction);
            SaveCameraCommand = new BaseCommand(SaveCameraAction);
            SelectionChangedCommand = new BaseCommand(SelectionChangedAction);
            DisplayCrossCommand = new BaseCommand(OnDisplayCross);
            LoadedCommand = new BaseCommand(OnLoaded);
            ClosingCommand = new BaseCommand(OnClosing);
            // TriggerModelChanged = new BaseCommand(TriggerModelChangedAction);
        }

        private void OnClosing(object obj)
        {
            hSmart.Dispose();
        }

        private void OnLoaded(object obj)
        {
            hSmart = (HSmartWindowControlWPF)obj;
            hSmart.HalconWindow.SetWindowParam("background_color", "#808080");

        }

        //显示十字线
        private void OnDisplayCross(object obj)
        {
            if (-1 >= DgvListIndex && DgvList.Count <= 0) return;
            DgvList[DgvListIndex].IsDisplayCross = !DgvList[DgvListIndex].IsDisplayCross;
        }


        #region DialogService

        public event Action<IDialogResult> RequestClose;
        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {

        }

        public void OnDialogOpened(IDialogParameters parameters)
        {

        }

        #endregion

        //private void TriggerModelChangedAction(object obj)
        //{
        //    if (DgvList.Count > 0 && DgvListIndex >= 0)
        //    {
        //        if (!DgvList[DgvListIndex].m_BConnected) return;
        //        DgvList[DgvListIndex].SetTrigger();

        //    }
        //}

        private void SelectionChangedAction(object obj)
        {

            //更新图像显示
            if (DgvList.Count > 0 && DgvListIndex >= 0)
            {
                foreach (var item in DgvList)
                {
                    item.SmartWindow = null;
                }

                DgvList[DgvListIndex].SmartWindow = hSmart;
            }
        }

        //将datagridview中的相机信息添加到Project中
        private void SaveCameraAction(object obj)
        {
            Project.Ins.mCameraList = DgvList.ToList();

        }

        //关闭窗体
        private void CloseWindowAction(object obj)
        {
            bool result = true;

            foreach (var item in DgvList)
            {
                item.SmartWindow = null;
                if (item.m_BConnected)
                {
                    item.m_tRIGGER = TRIGGER_MODE.软件触发;
                    item.SetTrigger();
                    item.SmartWindow = null;
                }
            }

            RequestClose.Invoke(new DialogResult(ButtonResult.OK));
        }

       




        /**
         * 1.先设置曝光事件
         * 2.设置增益
         * 3.设置触发模式
         * 
         * **/
        private void CaptrueContinueAction(object obj)
        {
            if (DgvList.Count <= 0) return;
            if (DgvListIndex <= -1)
                return;
            if (!DgvList[DgvListIndex].m_BConnected)
            {
                MessageBox.Show("先打开连接，再执行采集");
                return;
            }
            // 设置曝光和增益
            bool res = DgvList[DgvListIndex].SetExposureTime();
            res &= DgvList[DgvListIndex].SetGain();
            // 设置触发模式
            DgvList[DgvListIndex].m_tRIGGER = TRIGGER_MODE.连续采集;
            res &= DgvList[DgvListIndex].SetTrigger();
            if (!res)
            {
                MessageBox.Show("触发模式设置失败");
                return;
            }
            DgvList[DgvListIndex].SmartWindow = hSmart;
            // 调用采集图像的方法
            res &= DgvList[DgvListIndex].CaptureImage();
            //附加十字线

        }

        //断开相机
        private void DisConnectAction(object obj)
        {

            if (DgvList.Count <= 0)
            {
                MessageBox.Show("请选择要断开的设备");
                return;
            }
            if (!DgvList[DgvListIndex].m_BConnected)
            {
                return;
            }

            // 断开设备的方法
            if (DgvList[DgvListIndex].DisConnectDev())
            {
                DgvList[DgvListIndex].m_BConnected = false;

                MessageBox.Show("断开设备成功");
            }
        }

        //连接相机
        private void ConnectAction(object obj)
        {
            if (DgvList.Count <= 0 || DgvListIndex < 0)
                return;
            if (null != DgvList[DgvListIndex] && DgvList[DgvListIndex].m_BConnected)
                return;//已连接则返回
            // 连接设备
            var flag = DgvList[DgvListIndex].ConnectDev(DgvList[DgvListIndex].Name);
            if (flag)
            {
                // 更新连接状态
                DgvList[DgvListIndex].m_BConnected = true;
                DgvList[DgvListIndex].SmartWindow = hSmart;
                MessageBox.Show("连接设备成功");
            }

        }

        /// <summary>
        /// 初始化表格的数据
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void InitializeDeviceData()
        {
            if (Project.Ins.mCameraList.Count > 0)
            {
                foreach (var item in Project.Ins.mCameraList)
                {
                    DgvList.Add(item);
                }
            }
            DgvListIndex = -1;
        }

        /// <summary>
        /// 删除所有
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void DelAllAction(object obj)
        {
            foreach (var item in DgvList)
            {
                if (item.m_BConnected)
                {
                    MessageBox.Show("当前设备处于连接状态，无法删除");
                    return;
                }
            }

            DgvList.Clear();
        }

        /// <summary>
        /// 删除选择的行
        /// </summary>
        /// <param name="obj"></param>
        private void DelAction(object obj)
        {
            var dg = (DataGrid)obj;
            var item = dg.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("请选择要删除的行");
                return;
            }
            var camera = (CameraBase)item;
            if (camera.m_BConnected)
            {
                MessageBox.Show("当前设备处于连接状态，无法删除");
                return;
            }
            // 移除表格显示
            DgvList.Remove((CameraBase)item);
        }

        /// <summary>
        /// 添加相机信息到表格中的方法
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void AddCameraAction(object obj)
        {
            try
            {
                //判断设备列表是否为空
                if (CameraNamesIndex <= -1 || CameraNames.Count() <= 0)
                {
                    MessageBox.Show("未选择相机名称");
                    return;
                }
                // 获取当前选择的相机名称
                var camName = CameraNames[CameraNamesIndex];
                //判断是否已添加列表
                int index = Project.Ins.mCameraList.FindIndex(c => c.Name == camName);
                if (index > -1)
                {
                    MessageBox.Show("设备已经添加至列表,无需重复添加！");
                    return;
                }

                // 定义相机变量
                CameraBase baseCamera = null;
                // 根据类型存储相机对象
                switch (cameraInfo.m_DeviceType)
                {
                    case DeviceType.NONE:
                        break;
                    case DeviceType.海康相机:
                        // 添加到设备列表
                        baseCamera = new HKCameraService(DeviceType.海康相机);

                        baseCamera.Name = camName;
                        baseCamera.m_DeviceType = cameraInfo.m_DeviceType;
                        // 添加到全局集合中
                        Project.Ins.mCameraList.Add(baseCamera);
                        // 添加到对应的相机信息集合中
                        DgvList.Add(baseCamera);
                        break;
                    case DeviceType.大华相机:
                        break;

                    default:
                        break;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 搜索相机并添对应数据到列表框中
        /// </summary>
        /// <param name="obj"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SearchAction(object obj)
        {
            if (null == obj) return;
            // 清空相机列表
            CameraNames.Clear();
            // 把值转换为设备枚举

            var deviceType = Enum.Parse<DeviceType>(obj + "");
            // 存储当前设备类型
            cameraInfo.m_DeviceType = deviceType;
            switch (deviceType)
            {
                case DeviceType.NONE:
                    break;
                case DeviceType.海康相机:
                    // 枚举设备的方法
                    HKCameraService.SearchCameras(out List<string> cameras);
                    if (cameras.Count > 0)
                    {
                        foreach (var cam in cameras)
                        {
                            CameraNames.Add(cam);
                        }
                        CameraNamesIndex = 0;
                    }

                    break;
                case DeviceType.大华相机:
                    break;
                default:
                    break;
            }

        }





    }
}
