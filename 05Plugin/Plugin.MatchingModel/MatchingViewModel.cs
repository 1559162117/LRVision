using Base;
using EventMgrLib;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Plugin.MatchingModel
{
    public class MatchingViewModel : BaseNotifyPropertyChanged
    {
        #region field
        MatchingParam param;
        private HDrawingObject drawingObject = new();
        private HSmartWindowControlWPF hSmart;
        private HImage hImage;
        FlowNodeInfo nodelInfo;
        FlowInfo flowInfo;
        private EventMgrLib.SubscriptionToken comfirmVarlinkSubscription;
        #endregion

        #region Prop

        private string _LinkName;


        /// <summary>链接图像的名称</summary>
        public string LinkName
        {
            get { return _LinkName; }
            set
            {
                _LinkName = value; OnPropertyChanged();
            }
        }
        #endregion



        #region Command

        public ICommand ClosingCommand { get; set; }
        public ICommand LoadedCommand { get; set; }
        public ICommand LinkCommand { get; set; }

        public ICommand DrawRectangle1Command { set; get; }//绘制学习区域

        public ICommand CreateModelCommand { set; get; }//创建模型

        public ICommand EditorModelCommand { set; get; }//编辑模型

        #endregion


        public MatchingViewModel(MatchingParam param, FlowNodeInfo nodelInfo)
        {
            this.nodelInfo = nodelInfo;
            this.param = param;
            //订阅参数设置界面
            if (param.InputImageName != null)
            {
                LinkName = $"{param.InputImageName.Item1}:{param.InputImageName.Item2}";
            }

            LoadedCommand = new BaseCommand(OnLoaded);
            ClosingCommand = new BaseCommand(OnClosing);
            LinkCommand = new BaseCommand(OnLink);
            DrawRectangle1Command=new BaseCommand(OnDrawRectangle);
            CreateModelCommand=new BaseCommand(OnCreateModel);
            EditorModelCommand=new BaseCommand(OnEditorModel);
            //订阅链接的变量配置事件（保持订阅对象引用，避免被弱引用回收导致回调不触发）
            //comfirmVarlinkSubscription = EventMgr.Ins.GetEvent<ComfirmVarlinkEvent>().Subscribe(
            //    InputImageNameChanged,
            //    EventMgrLib.ThreadOption.PublisherThread,
            //    true,
            //    o => o.LinkName.StartsWith($"{nodelInfo.NodeName}")
            //);

            //获取订阅token,方便在窗体关闭时取消订阅，避免内存泄漏
            comfirmVarlinkSubscription = EventMgr.Ins.GetEvent<ComfirmVarlinkEvent>().Subscribe(
                          InputImageNameChanged);
        }

        //编辑模型
        private void OnEditorModel(object obj)
        {
            
        }
        //创建模型
        private void OnCreateModel(object obj)
        {
           
        }
        //绘制学习区域
        private void OnDrawRectangle(object obj)
        {
            if (hImage.Key == 0)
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

            HalconHelper.CreateROI(ref drawingObject, hSmart.HalconWindow, DrawShape.Rectangle1, width, height);
        }

        //配置变量完成后
        private void InputImageNameChanged(ComfirmVarlinkParam varParam)
        {
            param.InputImageName = new(varParam.NodeName, varParam.VarName);
            LinkName = $"{param.InputImageName.Item1}:{param.InputImageName.Item2}";

            var variable = flowInfo.VarModule.Find(c => c.ModuleName == param.InputImageName.Item1 && c.VarName == param.InputImageName.Item2);
            if (variable != null && variable.VarValue != null)
            {
                hSmart.HalconWindow.ClearWindow();
                hImage = (HImage)variable.VarValue;
                hSmart.HalconWindow.DispObj(hImage); // 显示图像
            }
        }

        //打开链接变量窗口
        private void OnLink(object obj)
        {

            OpenVarLinkParam openVarLinkParam = new()
            {
                LinkName = $"{nodelInfo.NodeName}_InputImageName",
                FlowName = nodelInfo.FlowName,
                NodeName = nodelInfo.NodeName,
                VariableType = VariableType.HImage
            };

            EventMgr.Ins.GetEvent<OpenVarLinkViewEvent>().Publish(openVarLinkParam);
        }

        private void OnClosing(object obj)
        {
            // 取消事件订阅
            try
            {
                if (comfirmVarlinkSubscription != null)
                {
                    EventMgr.Ins.GetEvent<ComfirmVarlinkEvent>().Unsubscribe(comfirmVarlinkSubscription);
                    comfirmVarlinkSubscription = null;
                }
            }
            catch { }

            if (hSmart != null)
            {
                hSmart.Dispose();
                drawingObject.Dispose();
            }
            // hImage.Dispose();这里不能所有的参数都不能在模块上Dispose，否则不能往下传递
        }

        private void OnLoaded(object obj)
        {
            hSmart = (HSmartWindowControlWPF)obj;
            hImage = new();

            // hSmart.HalconWindow.SetWindowParam("background_color", "#808080");

            if (param.InputImageName != null)
            {
                //获取当前流程
                flowInfo = Project.Ins.FlowInfos.FindLast(c => c.FlowName == nodelInfo.FlowName);
                var variable = flowInfo.VarModule.Find(c => c.ModuleName == param.InputImageName.Item1 && c.VarName == param.InputImageName.Item2);
                if (variable != null && variable.VarValue != null)
                {
                    hImage = (HImage)variable.VarValue;
                    if (hImage.Key == 0) return;
                    hSmart.HalconWindow.DispObj(hImage); // 显示图像
                    hSmart.SetFullImagePart();
                }
            }
        }
    }
}
