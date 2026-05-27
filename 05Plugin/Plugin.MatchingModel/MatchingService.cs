using Base;
using EventMgrLib;
using HalconDotNet;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Plugin.MatchingModel
{
    [Serializable]
    [Category("检测识别")]
    [DisplayName("模板匹配")]
    [Description("\uee42")]
    public class MatchingService : AbstractPlugin
    {

        MatchingView view;
        MatchingViewModel viewModel;
        MatchingParam param = new();
        FlowInfo flowInfo;











        public MatchingService()
        {

        }



        #region 重写Plugin虚函数
        public override bool RunPlugin()
        {
            return true;
        }

        public override void RunWindow()
        {
            FlowNodeInfo flowNodeInfo = flowInfo.FlowNodes.Find(x => x.NodeName == NodeName);
            view = new();
            viewModel = new(param, flowNodeInfo);
            view.DataContext = viewModel;

            view.Owner = Application.Current.MainWindow;
            //这里绑定事件用来执行模块运行任务
            var res = view.ShowDialog();

            view = null;
            viewModel = null;

        }

        public override void Initialize()
        {
            //获取当前流程
            flowInfo = Project.Ins.FlowInfos.FindLast(c => c.FlowName == FlowName);

            param.InputImageName = new("", "");

            //自动获取上个一模块的相匹配的图像

            int index = flowInfo.FlowNodes.FindIndex(c => c.NodeName == NodeName);

            for (int i = index - 1; i > -1; i--)
            {

                var res = flowInfo.VarModule.Find(c => c.ModuleName == flowInfo.FlowNodes[i].NodeName && c.VarType == VariableType.HImage);
                if (res == null) continue;
                else
                {
                    param.InputImageName = new(res.ModuleName, res.VarName);
                    break;
                }
            }


            //订阅参数设置界面
            EventMgr.Ins.GetEvent<MatchingModelEvent>().Subscribe(OnConfirm);

        }

        private void OnConfirm(MatchingParam param)
        {

        }

        #endregion




    }

    /// <summary>
    /// 当前模块参数
    /// </summary>

    public struct MatchingParam
    {

        public Tuple<string, string> InputImageName;//输入图像名称



    }
    /// <summary>
    /// 优化模式
    /// </summary>
    public enum Optimization
    {
        [EnumDescription("auto")]
        自动,
        [EnumDescription("no_pregeneration")]
        精细,
        [EnumDescription("pregeneration")]
        精简
    }

    /// <summary>
    /// 对比极性
    /// </summary>
    public enum Metric
    {
        [EnumDescription("use_polarity")]
        黑白对比一致,
        [EnumDescription("ignore_color_polarity")]
        黑白对比不一致,
        [EnumDescription("ignore_global_polarity")]
        黑白对比局部不一致
    }


    public class MatchingModelEvent : PubSubEvent<MatchingParam> { }









}
