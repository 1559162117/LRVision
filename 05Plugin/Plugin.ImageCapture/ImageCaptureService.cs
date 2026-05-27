using Base;
using EventMgrLib;
using HalconDotNet;
using Microsoft.Xaml.Behaviors.Media;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Diagnostics;
using System.DirectoryServices;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Media.Media3D;
using System.Xml.Linq;

namespace Plugin.ImageCapture
{
    [Serializable]
    [Category("图像处理")]
    [DisplayName("图像采集")]
    [Description("\ue60b")]
    public class ImageCaptureService : AbstractPlugin
    {

        private ImageCaptureViewModel viewModel;

        private ImageCaptureView view;

        //要加入的参数
        //运行时，选择的时文件，目录，还是相机（相机还要保存增益，曝光）
        //还需将保存的图片加入VarModule参数列表当中，给外部调用;
        //给个标志位，首次运行时，设置增益，曝光一次


        [JsonProperty]
        private ImageCaptureParam param;

        //选定的相机
        private CameraBase camera;
        //选定的文件集合
        private List<string> fileNameList = new();
        //读取到的图像
        private HImage image = new();

        private HObject region = new HObject();

        //reduce后的图像
        private HObject reduceImage = new HObject();

        private int fileIndex = 0;
        List<Variable> varList;
        public ImageCaptureService()
        {
            EventMgr.Ins.GetEvent<ImageCaptureEvent>().Subscribe(OnConfirm);
        }




        private void OnConfirm(ImageCaptureParam param)
        {
            this.param = param;
            IsFristRun = true;

            //获取当前对应的流程
            int index = Project.Ins.FlowInfos.FindIndex(c => c.FlowName == FlowName);
            if (index < 0)
            {
                MessageBox.Show($"错误，当前项目中不存在流程《{FlowName}》");
            }
            varList = Project.Ins.FlowInfos[index].VarModule;

            Variable.AddVarList(varList, NodeName, VariableType.HImage, ParamName.采集原图.ToString(), image);
            Variable.AddVarList(varList, NodeName, VariableType.ROI_Param, ParamName.ROI.ToString(), param.ROI);

            if (param.OutPutReduceHObject)
            {
                Variable.AddVarList(varList, NodeName, VariableType.HImage, ParamName.裁剪后图像.ToString(), null);
            }
            else
            {
                varList.Remove(varList.Find(v => v.VarName == ParamName.裁剪后图像.ToString()));

                reduceImage.Dispose();
                region.Dispose();
            }
        }

        public override bool RunPlugin()
        {
            if (IsFristRun)
            {
                //获取当前对应的流程
                int index = Project.Ins.FlowInfos.FindIndex(c => c.FlowName == FlowName);
                varList = Project.Ins.FlowInfos[index].VarModule;

                //获取ROI区域
                switch (param.ROI.DrawShape)
                {
                    case DrawShape.Circle:

                        HOperatorSet.GenCircle(out region, param.ROI.Param1, param.ROI.Param2, param.ROI.Param3);
                        break;
                    case DrawShape.Rectangle1:
                        HOperatorSet.GenRectangle1(out region, param.ROI.Param1, param.ROI.Param2, param.ROI.Param3, param.ROI.Param4);
                        break;
                    default:
                        break;
                }
            }
            //根据采集类型运行

            switch (param.CaptureTypes)
            {
                case CaptureTypes.相机采集:

                    if (IsFristRun)
                    {
                        camera = Project.Ins.mCameraList.FirstOrDefault(c => c.Name == param.CameraName);
                    }
                    if (camera == null || !camera.m_BConnected) return false;
                    camera.CaptureOneImage();
                    image = camera.m_Image;
                    IsFristRun = false;
                    break;
                case CaptureTypes.指定目录:
                    //查找文件是否存在
                    if (string.IsNullOrEmpty(param.FileName) || !Directory.Exists(param.FileName)) return false;
                    if (IsFristRun)
                    {
                        fileNameList.Clear();
                        var files = Directory.GetFiles(param.FileName, "*.*", SearchOption.AllDirectories).Where(s => s.EndsWith(".jpg") || s.EndsWith(".png") || s.EndsWith(".bmp") || s.EndsWith(".jpg"));
                        if (files.Any())
                        {
                            fileNameList = files.ToList();
                        }
                        fileIndex = 0;
                    }
                    if (fileNameList.Count <= 0) return false;
                    image.ReadImage(fileNameList[fileIndex]);
                    fileIndex = fileIndex >= fileNameList.Count - 1 ? 0 : ++fileIndex;
                    IsFristRun = false;
                    break;
                case CaptureTypes.指定图像:
                    //查找文件是否存在
                    if (string.IsNullOrEmpty(param.FileName) || !File.Exists(param.FileName)) return false;
                    image.ReadImage(param.FileName);
                    IsFristRun = false;
                    break;
                default:
                    return false;
            }

            //更新输出数据
            Variable.SetVarList(varList, ParamName.采集原图.ToString(), image);
            Variable.SetVarList(varList, ParamName.ROI.ToString(), param.ROI);
            if (param.OutPutReduceHObject)
            {
                HOperatorSet.ReduceDomain(image, region, out reduceImage);
                Variable.SetVarList(varList, ParamName.裁剪后图像.ToString(), new HImage(reduceImage));
            }
            return true;

        }

        public override void RunWindow()
        {
            view = new();
            viewModel = new(param);
            view.DataContext = viewModel;

            view.Owner = Application.Current.MainWindow;
            //这里绑定事件用来执行模块运行任务
            var res = view.ShowDialog();
            //if (res ?? false)
            //{
            //    //正确返回，保存参数

            //    //1。先清空
            //    VarModule.Clear();
            //    //2.再重新添加
            //    VarModule.Add(new Variable(NodeName, 0, VariableType.HImage, "Image", image));
            //    //设为首次运行
            //    isFristRun = false;
            //}
            view = null;
            viewModel = null;
        }

        private void Btn_Execute_Click(object sender, RoutedEventArgs e)
        {
            RunPlugin();
        }


    }


    public class ImageCaptureEvent : PubSubEvent<ImageCaptureParam>
    {

    }



    /// <summary>
    /// 窗体需传回的参数
    /// </summary>
    [Serializable]
    public struct ImageCaptureParam
    {
        // <summary>选择的相机</summary>
        public string CameraName { set; get; }


        /// <summary>读取相机模式</summary>
        public CaptureTypes CaptureTypes { set; get; }


        /// <summary>文件路径或目录</summary>
        public string FileName { set; get; }
        /// <summary>ROI参数</summary>
        public ROI_Param ROI { set; get; }

        //判断是否输出reduce_domian后的图像
        public bool OutPutReduceHObject { set; get; }
    }

    public enum ParamName
    {
        ROI,
        采集原图,
        裁剪后图像

    }



}
