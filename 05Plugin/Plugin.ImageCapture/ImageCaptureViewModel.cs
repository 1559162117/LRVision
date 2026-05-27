using Base;
using EventMgrLib;
using HalconDotNet;
using Loger;
using Microsoft.Win32;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace Plugin.ImageCapture
{

    public class ImageCaptureViewModel : BaseNotifyPropertyChanged
    {

        #region Field

        private HDrawingObject drawingObject = new();

        /// <summary>文件路径集合</summary>
        private List<string> fileList;
        private bool fristRun = true;//首次执行
        private HSmartWindowControlWPF hSmart;
        private HImage hImage;
        private int fileIndex;

        private ImageCaptureParam param;


        #endregion

        #region Prop





        private CaptureTypes _CaptrueEnum;

        public CaptureTypes CaptrueEnum
        {
            get { return _CaptrueEnum; }
            set
            {
                _CaptrueEnum = value; OnPropertyChanged();
            }
        }


        private DrawShape _DrawShape = DrawShape.Rectangle1;

        public DrawShape DrawShape
        {
            get { return _DrawShape; }
            set
            {
                _DrawShape = value; OnPropertyChanged();
            }
        }

        private ROI_Param _Roi;

        public ROI_Param ROI
        {
            get { return _Roi; }
            set { _Roi = value; OnPropertyChanged(); }
        }



        private string _FileName;

        /// <summary>选定的文件</summary>
        public string FileName
        {
            get { return _FileName; }
            set { _FileName = value; OnPropertyChanged(); }
        }


        private string _DirName;

        /// <summary>选定的目录</summary>
        public string DirName
        {
            get { return _DirName; }
            set { _DirName = value; OnPropertyChanged(); }
        }

        private CameraBase _Camera;

        /// <summary>选定的相机</summary>
        public CameraBase Camera
        {
            get { return _Camera; }
            set { _Camera = value; OnPropertyChanged(); }
        }

        private bool _OutPutReduceHObject;

        public bool OutPutReduceHObject
        {
            get { return _OutPutReduceHObject; }
            set { _OutPutReduceHObject = value; OnPropertyChanged(); }
        }







        public ObservableCollection<CameraBase> CameraList { set; get; } = new();








        #endregion

        #region Command


        public ICommand SelecteFileCommand { get; set; }//选择目录命令

        public ICommand SearchFileCommand { get; set; }

        public ICommand ExecuteCommand { set; get; }//执行命令

        public ICommand ConfirmCommand { get; set; } //保存配置命令

        public ICommand LoadedCommand { set; get; }
        public ICommand ClosingCommand { set; get; }

        public ICommand CreateROICommand { set; get; }
        public ICommand GenROICommand { set; get; }
        public ICommand ReDrawROICommand { set; get; }


        #endregion


        public ImageCaptureViewModel(ImageCaptureParam param)
        {

            SelecteFileCommand = new BaseCommand(OnSelecteFile);
            SearchFileCommand = new BaseCommand(OnSearchFile);
            ExecuteCommand = new BaseCommand(OnExecute);
            ConfirmCommand = new BaseCommand(OnConfirm);
            LoadedCommand = new BaseCommand(OnLoaded);
            ClosingCommand = new BaseCommand(OnClosing);
            CreateROICommand = new BaseCommand(OnCreateROI);
            GenROICommand = new BaseCommand(OnGenROI);
            ReDrawROICommand = new BaseCommand(OnReDrawROI);
            this.param = param;


        }

        private void OnSearchFile(object obj)
        {
            OnSelecteFile(null);
        }

        #region ROIMathods
        private void OnReDrawROI(object obj)
        {
            //清理ROI
            HalconHelper.ClearROI(drawingObject, hSmart.HalconWindow);
            //重新加载图像
            hSmart.HalconWindow.ClearWindow();  // 先清空窗口
            HalconWindowHelper.SetAdaptiveImagePart(hSmart, hImage);
        }

        private void OnGenROI(object obj)
        {
            ROI_Param roi = new();
            if (HalconHelper.GenROIShapeAndDisp(drawingObject, hSmart.HalconWindow, ref roi))
            {
                ROI = roi;
            }
        }

        private void OnCreateROI(object obj)
        {
            if (hImage.Key==0)
            {
                MessageBox.Show("输入图像为空");
                return;
            }
            if (drawingObject.Handle != 0)
            {
                //清理ROI
                HalconHelper.ClearROI(drawingObject, hSmart.HalconWindow);

            }

            //重新加载图像
            hSmart.HalconWindow.ClearWindow();  // 先清空窗口
            HalconWindowHelper.SetAdaptiveImagePart(hSmart, hImage);

            HOperatorSet.GetImageSize(hImage, out HTuple width, out HTuple height);

            HalconHelper.CreateROI(ref drawingObject, hSmart.HalconWindow, DrawShape, width, height);
        }

        #endregion

        //关闭窗体
        private void OnClosing(object obj)
        {
            hSmart.Dispose();
            hImage.Dispose();
        }

        //加载窗体
        private void OnLoaded(object obj)
        {
            //读取项目的相机列表
            foreach (var item in Project.Ins.mCameraList)
            {
                CameraList.Add(item);
            }

            hSmart = (HSmartWindowControlWPF)obj;
            hImage = new();
            //必须在loaded事件之后才能得到HalconWindow，因为他会延时渲染，狗日的。而且当Lisence过期后，这个也get不到，会报对象为null错误
            hSmart.HalconWindow.SetWindowParam("background_color", "#808080");
            CaptrueEnum = param.CaptureTypes;
            switch (CaptrueEnum)
            {
                case CaptureTypes.相机采集:
                    Camera = CameraList.FirstOrDefault(c => c.Name == param.CameraName);
                    break;
                case CaptureTypes.指定目录:
                    DirName = param.FileName;
                    var files = Directory.GetFiles(DirName, "*.*", SearchOption.AllDirectories).Where(s => s.EndsWith(".jpg") || s.EndsWith(".png") || s.EndsWith(".bmp") || s.EndsWith(".jpg"));
                    if (files.Any())
                    {
                        fileList = files.ToList();
                    }
                    break;
                case CaptureTypes.指定图像:
                    FileName = param.FileName;
                    break;
                default:
                    break;
            }

            ROI = param.ROI;
            DrawShape = param.ROI.DrawShape;

            OutPutReduceHObject = param.OutPutReduceHObject;
        }

        //配置
        private void OnConfirm(object obj)
        {
            if (obj is Window wd)
            {
                //将参数返回给上层
                param.CaptureTypes = CaptrueEnum;
                switch (CaptrueEnum)
                {
                    case CaptureTypes.指定图像:
                        if (string.IsNullOrEmpty(FileName))
                        {
                            MessageBox.Show("指定图像路径为空");
                            return;
                        }
                        param.FileName = FileName;
                        break;
                    case CaptureTypes.指定目录:
                        if (string.IsNullOrEmpty(DirName))
                        {
                            MessageBox.Show("指定图像目录为空");
                            return;
                        }
                        param.FileName = DirName;
                        break;
                    case CaptureTypes.相机采集:
                        if (Camera == null || string.IsNullOrEmpty(Camera.Name))
                        {
                            MessageBox.Show("指定采集相机为空");
                            return;
                        }
                        param.CameraName = Camera.Name;
                        break;
                    default:
                        param.FileName = "";
                        break;
                }
                if (ROI.DrawShape == DrawShape.None || ROI.Param1 == 0)
                {
                    MessageBox.Show("ROI区域不正确");
                    return;
                }
                param.OutPutReduceHObject = OutPutReduceHObject;
                param.ROI = ROI;
                //  wd.DialogResult = true;
                EventMgr.Ins.GetEvent<ImageCaptureEvent>().Publish(param);//发布事件
                wd.Close();//光闭窗体
            }
            else
            {
                return;
            }
        }

        //执行
        private void OnExecute(object obj)
        {
            switch (CaptrueEnum)
            {
                case CaptureTypes.指定图像:
                    if (File.Exists(FileName))
                    {
                        //1.读取图像
                        hImage.ReadImage(FileName);

                        hSmart.HalconWindow.ClearWindow();  // 先清空窗口
                        hSmart.HalconWindow.DispObj(hImage); // 显示图像
                        hSmart.SetFullImagePart();//
                    }
                    break;
                case CaptureTypes.指定目录:
                    if (fileList != null)
                    {
                        //1.读取图像
                        hImage.ReadImage(fileList[fileIndex]);
                        fileIndex = fileIndex >= fileList.Count - 1 ? 0 : ++fileIndex;
                        // 2. 显示到 HSmartWindowControlWPF
                        hSmart.HalconWindow.ClearWindow();  // 先清空窗口
                        hSmart.HalconWindow.DispObj(hImage); // 显示图像
                        hSmart.SetFullImagePart();
                    }
                    break;
                case CaptureTypes.相机采集:
                    //非空判断
                    if (Camera == null) return;
                    //1.先判断是否连接
                    if (!Camera.m_BConnected)
                    {
                        Camera.ConnectDev(Camera.Name);
                    }
                    //2.读取一张图像
                    bool res = Camera.CaptureOneImage();
                    if (res)
                    {
                        hSmart.HalconWindow.ClearWindow();  // 先清空窗口
                        hImage = Camera.m_Image;
                        HalconWindowHelper.SetAdaptiveImagePart(hSmart, hImage);
                    }
                    break;
                default:
                    return;
            }
            // 在窗口中高亮显示 ROI 区域
            hSmart.HalconWindow.SetColor("blue");
            hSmart.HalconWindow.SetLineWidth(1);
            hSmart.HalconWindow.SetDraw("margin");
            //附加ROI
            if (DrawShape != DrawShape.None)
            {
                switch (DrawShape)
                {
                    case DrawShape.None:
                        break;
                    case DrawShape.Circle:
                        hSmart.HalconWindow.DispCircle(ROI.Param1, ROI.Param2, ROI.Param3);
                        break;
                    case DrawShape.Rectangle1:
                        hSmart.HalconWindow.DispRectangle1(ROI.Param1, ROI.Param2, ROI.Param3, ROI.Param4);
                        break;
                    default:
                        return;
                }
                fristRun = false;
            }
        }

        //选中加载模式
        private void OnSelecteFile(object obj)
        {
            bool? res;
            switch (CaptrueEnum)
            {
                case CaptureTypes.指定目录:

                    var dialog = new OpenFolderDialog();
                    dialog.Multiselect = false;
                    res = dialog.ShowDialog();
                    if (res ?? false)
                    {
                        var files = Directory.GetFiles(dialog.FolderName, "*.*", SearchOption.AllDirectories).Where(s => s.EndsWith(".jpg") || s.EndsWith(".png") || s.EndsWith(".bmp") || s.EndsWith(".jpg"));
                        if (files.Any())
                        {
                            fileList = files.ToList();
                            DirName = dialog.FolderName;
                        }
                        else
                        {
                            DirName = "";
                            fileList = null;
                        }
                    }
                    break;
                case CaptureTypes.指定图像:
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "image|*.png;*.jpeg;*.bmp";
                    res = openFileDialog.ShowDialog();
                    if (res ?? false)
                    {
                        FileName = openFileDialog.FileName; ;
                    }
                    else
                    {
                        FileName = "";
                    }
                    break;
                default:
                    break;
            }
        }






    }
}
