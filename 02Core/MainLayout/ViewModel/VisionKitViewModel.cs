using Assets;
using Base;
using Common;
using DialogShow;
using EventMgrLib;
using HalconDotNet;
using Loger;
using System.CodeDom;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Net;
using System.Security.Cryptography.Pkcs;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Linq;
using ToolsLib;

namespace MainLayout
{
    public class VisionKitViewModel : BaseNotifyPropertyChanged
    {
        #region field
        private int _SelectedIndex = -1;
        private DisplayView dispView;
        private FlowEditorView flowEView;
        #endregion



        #region Prop

        /// <summary>
        /// 当前选中的流程
        /// </summary>
        public int SelectedIndex
        {
            get { return _SelectedIndex; }
            set
            {
                //这里添加流程选中改变事件，选中时，同步更行流程编辑界面，并将对应的流程数据同步到流程编辑界面
                Set(ref _SelectedIndex, value, new Action(() =>
                {
                    OnFlowSelectChanged();
                }));
            }
        }

        public ObservableCollection<string> FlowList { set; get; } = new();

        public ICommand CopyFlowCommand { set; get; }
        public ICommand DeleteFlowCommand { set; get; }
        public ICommand AddNewFlowCommand { set; get; }
        public ICommand RenameCommand { get; set; }
        #endregion

        public VisionKitViewModel(DisplayView DispView, FlowEditorView FlowEView)
        {
            AddNewFlowCommand = new BaseCommand(OnAddNewFlow);
            DeleteFlowCommand = new BaseCommand(OnDeleteFlow);
            CopyFlowCommand = new BaseCommand(OnCopyFlow);
            dispView = DispView;
            flowEView = FlowEView;
            IniToKitView();
            IniToFlowEView();

            LoadProject();

            //订阅新建项目方法
            EventMgr.Ins.GetEvent<CreateProjectEvent>().Subscribe(OnCreatePro);

        }

        private void OnCreatePro()
        {
            //【1】先移除流程
            FlowList.Clear();
            SelectedIndex = -1;
        }

        /// <summary>加载项目</summary>
        private void LoadProject()
        {
            //【1】先移除流程
            FlowList.Clear();
            if (Project.Ins.FlowInfos.Count <= 0) return;
            //【2】添加流程
            foreach (var item in Project.Ins.FlowInfos)
            {
                FlowList.Add(item.FlowName);
            }
            SelectedIndex = 0;
        }

        /// <summary>初始化VisionKitView界面</summary>
        private void IniToKitView()
        {

            foreach (var item in Project.Ins.FlowInfos)
            {
                FlowList.Add(item.FlowName);
            }
        }

        /// <summary>初始化FlowEditorView界面 </summary>
        private void IniToFlowEView()
        {

            //给流程编辑界面添加拖拽事件
            flowEView.flowEditorScrollViewer.Drop += FlowEditor_Drop;

            flowEView.flowEditorScrollViewer.SelectedValuePath = "Content";
            //向ToolBar中添加按钮

            //运行一次按钮
            Button oneRun = new Button();
            oneRun.Content = "\ue8e3";
            oneRun.Margin = new Thickness(5, 0, 0, 0);
            oneRun.Width = 30;
            oneRun.Height = 30;
            oneRun.FontSize = 25;
            oneRun.Foreground = new SolidColorBrush(Color.FromRgb(113, 96, 232));
            oneRun.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            oneRun.ToolTip = "运行一次";
            oneRun.Click += OneRun_Click;

            //循环运行
            Button cyclicRun = new Button();
            cyclicRun.Content = "\ue70a";
            cyclicRun.Margin = new Thickness(5, 0, 0, 0);
            cyclicRun.Width = 30;
            cyclicRun.Height = 30;
            cyclicRun.FontSize = 23;
            cyclicRun.Foreground = new SolidColorBrush(Color.FromRgb(0, 121, 125));
            cyclicRun.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            cyclicRun.ToolTip = "循环运行";
            cyclicRun.Click += CyclicRun_Click;

            //停止运行
            Button stopRun = new Button();
            stopRun.Content = "\ue6cf";
            stopRun.Margin = new Thickness(5, 0, 0, 0);
            stopRun.Width = 30;
            stopRun.Height = 30;
            stopRun.FontSize = 30;
            stopRun.FontWeight = FontWeights.Bold;
            stopRun.Foreground = new SolidColorBrush(Color.FromRgb(252, 121, 125));
            stopRun.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            stopRun.ToolTip = "停止运行";
            stopRun.Click += StopRun_Click;

            Separator sp = new Separator();
            sp.Margin = new Thickness(10, 0, 0, 0);

            //禁用节点
            Button disable = new Button();
            disable.Content = "\ueb7c";
            disable.Margin = new Thickness(5, 0, 0, 0);
            disable.FontSize = 18;
            disable.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            disable.ToolTip = "禁用节点";
            disable.Click += Disable_Click;

            //删除节点
            Button delete = new Button();
            delete.Content = "\ue61a";
            delete.Margin = new Thickness(5, 0, 0, 0);
            delete.FontSize = 15;
            delete.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            delete.ToolTip = "删除节点";
            delete.Click += Delete_Click;

            Separator sp2 = new Separator();
            sp2.Margin = new Thickness(10, 0, 0, 0);

            //上移节点
            Button moveUp = new Button();
            moveUp.Content = "\ue656";
            moveUp.Margin = new Thickness(5, 0, 0, 0);
            moveUp.FontSize = 15;
            moveUp.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            moveUp.ToolTip = "上移节点";
            moveUp.Click += MoveUp_Click;

            //下移节点
            Button moveDown = new Button();
            moveDown.Content = "\ue7b5";
            moveDown.Margin = new Thickness(5, 0, 0, 0);
            moveDown.FontSize = 15;
            moveDown.Style = (Style)(flowEView.FindResource("AddFlowButton"));
            moveDown.ToolTip = "上移节点";
            moveDown.Click += MoveDown_Click;

            //将这些控件添加到ToolBar中
            flowEView.toolBar.Items.Add(oneRun);
            flowEView.toolBar.Items.Add(cyclicRun);
            flowEView.toolBar.Items.Add(stopRun);
            flowEView.toolBar.Items.Add(sp);
            flowEView.toolBar.Items.Add(disable);
            flowEView.toolBar.Items.Add(delete);
            flowEView.toolBar.Items.Add(sp2);
            flowEView.toolBar.Items.Add(moveUp);
            flowEView.toolBar.Items.Add(moveDown);
        }



        #region Command

        //复制流程
        private void OnCopyFlow(object obj)
        {
            //if (string.IsNullOrEmpty(SelectedItem))
            //{
            //    return;
            //}
            //string name = "";
            //DialogService.Ins.ShowDialog("ModifyNameView", (result) =>
            //{
            //    if (result.Result == ButtonResult.OK)
            //    {
            //        if (!result.Parameters.ContainsKey("Name"))
            //            return;
            //        name = result.Parameters.GetValue<string>("Name");
            //    }
            //});
            //var mapping = VisionContext.FlowNameToVisionToolMapping;
            //if (string.IsNullOrEmpty(name)) return;

            //if (mapping.ContainsKey(name))
            //{
            //    MessageBox.Show("流程名称已存在");
            //    return;
            //}
            ////创建当前流程对应的流程名称与对应处理工具的字典
            //var nodeToToolMapping = new OrderedDictionary<string, IVisionTool>();
            //VisionContext.FlowNameToVisionToolMapping.Add(name, nodeToToolMapping);
            ////添加到上下文对象中
            ////循环添加
            //var nodeNames = VisionContext.GetFlowDicByFlowName(SelectedItem).Keys;
            //for (int i = 0; i < nodeNames.Count; i++)
            //{
            //    //重新创建IVisionTool对象
            //    IVisionTool oldTool = VisionContext.GetFlowDicByFlowName(SelectedItem)[nodeNames[i]];

            //    //【1】获取对应插件的信息
            //    ModuleInfo info = PluginService.pluginList.First(s => s.Icon == oldTool.Icon);
            //    //【2】根据插件信息ModuleInfo创建工具实例
            //    IVisionTool newTool = (IVisionTool)Activator.CreateInstance(info.PluginType);
            //    //【3】给属性赋值
            //    newTool.CostTime = 0;
            //    newTool.FlowName = name;
            //    newTool.ToolName = oldTool.ToolName;
            //    newTool.IsEnable = true;
            //    newTool.ExStatus = ExStatus.Nomarl;
            //    newTool.Icon = info.Icon;
            //    newTool.NodeName = oldTool.NodeName;
            //    nodeToToolMapping.Add(nodeNames[i], newTool);
            //}
            //SelectedItem = name;
        }

        //删除流程
        private void OnDeleteFlow(object obj)
        {
            if (SelectedIndex <= -1)
                return;

            if (MessageBox.Show($"是否删除当前流程【{FlowList[SelectedIndex]}】？", "删除确认", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                Project.Ins.FlowInfos.RemoveAt(SelectedIndex);
                FlowList.RemoveAt(SelectedIndex);
            }
        }


        //添加流程
        private void OnAddNewFlow(object obj)
        {
            var id = Project.Ins.CreateFlow();
            if (id == -1) return;
            var name = Project.Ins.GetFlowInfoById(id).FlowName;
            FlowList.Add(name);
            //添加日志
            Logger.AddLog($"新建流程:{name}", eMsgType.Info, false);
            SelectedIndex = Project.Ins.FlowInfos.Count - 1;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 流程改变时，同步更新流程编辑界面
        /// </summary>
        private void OnFlowSelectChanged()
        {
            flowEView.flowEditorScrollViewer.Items.Clear();
            //未选中时，清空流程编辑界面，不接受拖拽
            if (SelectedIndex <= -1)
            {
                flowEView.flowEditorScrollViewer.AllowDrop = false;
                return;
            }
            flowEView.flowEditorScrollViewer.AllowDrop = true;

            UpdateListBox(SelectedIndex);

        }

        /// <summary>
        /// 流程编辑界面拖拽事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FlowEditor_Drop(object sender, DragEventArgs e)
        {
            if (e.AllowedEffects != DragDropEffects.Copy)
                return;
            if (SelectedIndex <= -1)
            {
                MessageBox.Show("当前选定流程为空");
                return;
            }
            /***********添加节点***********************/
            //【1】获取拖拽模块名称
            var toolName = e.Data.GetData(typeof(string)).ToString();
            //【2】创建节点
            FlowInfo flowInfo = Project.Ins.FlowInfos[SelectedIndex];

            FlowNodeInfo nodeInfo;//创建流程节点


            //循环判断并创建唯一名称
            int suffix = 1;
            string _NodeName = $"{toolName}{suffix}";
            while (true)
            {
                int count = flowInfo.FlowNodes.Count(c => c.NodeName.Contains(_NodeName));


                if (count == 0)
                {
                    nodeInfo = new(_NodeName);
                    break;
                }
                else
                {
                    suffix++;
                    _NodeName = $"{toolName}{suffix}";
                }

            }

            nodeInfo.FlowName = flowInfo.FlowName;//设置节点所属流程名称
                                                  //  nodeInfo.NodeId ;//设置节点Id
            nodeInfo.Enable = true;//默认启用节点
            //【3】创建Plugin对象
            //更具模块名称获取插件信息ModuleInfo
            ModuleInfo info = PluginService.pluginList.First(m => m.PluginName == toolName);
            //根据模块信息ModuleInfo创建工具实例
            AbstractPlugin tool = (AbstractPlugin)Activator.CreateInstance(info.PluginType);
            //设置模块图标对应的UniCode字符
            tool.PluginIcon = info.Icon;
            //设置模块名称
            tool.PluginName = toolName;
            //设置对应流程名称
            tool.FlowName = flowInfo.FlowName;
            //设置节点名称
            tool.NodeName = nodeInfo.NodeName;
            //【4】将AbstractPlugin添加到FlowNodeInfo
            nodeInfo.Plugin = tool;
            //【5】将FlowNodeInfo添加到FlowInfo
            flowInfo.FlowNodes.Add(nodeInfo);


            //【6】创建listBioxItem控件，并引用资源的FlowNode样式
            ListBoxItem listBoxItem = new();
            listBoxItem.Style = (Style)(flowEView.FindResource("FlowNode"));
            listBoxItem.Content = nodeInfo;
            //【7】添加到listBox中
            flowEView.flowEditorScrollViewer.Items.Add(listBoxItem);

            //【8】 给工具添加事件处理
            listBoxItem.MouseDoubleClick += (s, e) =>
            {
                e.Handled = true;
                tool.RunWindow();
            };

            //初始化模块参数
            tool.Initialize();
        }


        #endregion

        #region FlowEViewMethods

        //运行一次
        private void OneRun_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedIndex <= -1) return;

            FlowInfo flowInfo = Project.Ins.FlowInfos[SelectedIndex];
            //这里设置为运行状态，因为 Project.Ins.OnceRun在子线程中运行。等待Project.Ins.OnceRun运行完成后再获取flowInfo.H_Image
            flowInfo.IsRunning = true;
            Project.Ins.OnceRun(SelectedIndex);

            while (flowInfo.IsRunning)
            {
                Thread.Sleep(20);
            }
            HWindow hWindow = dispView.smartControl.HalconWindow;
            hWindow.ClearWindow();
            if (flowInfo.H_Image?.Key != 0)
            {
                HOperatorSet.DispImage(flowInfo.H_Image, hWindow);
            }


        }


        private void MoveDown_Click(object sender, RoutedEventArgs e)
        {
            var node = flowEView.flowEditorScrollViewer.SelectedValue;
            if (node == null) return;
            if (node is FlowNodeInfo tool)
            {
                int index = Project.Ins.FlowInfos[SelectedIndex].FlowNodes.IndexOf(tool);
                if (index >= Project.Ins.FlowInfos[SelectedIndex].FlowNodes.Count - 1)
                    return;
                Project.Ins.FlowInfos[SelectedIndex].FlowNodes.TrySwap(index, index + 1);
                flowEView.flowEditorScrollViewer.MoveSelectedDown();
            }
        }

        private void MoveUp_Click(object sender, RoutedEventArgs e)
        {
            var node = flowEView.flowEditorScrollViewer.SelectedValue;
            if (node == null) return;
            if (node is FlowNodeInfo tool)
            {
                int index = Project.Ins.FlowInfos[SelectedIndex].FlowNodes.IndexOf(tool);
                if (index <= 0)
                    return;
                Project.Ins.FlowInfos[SelectedIndex].FlowNodes.TrySwap(index, index - 1);
                flowEView.flowEditorScrollViewer.MoveSelectedUp();
            }
        }

        //删除插件模块
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var node = flowEView.flowEditorScrollViewer.SelectedValue;

            var index = flowEView.flowEditorScrollViewer.SelectedIndex;
            if (node == null) return;
            if (node is FlowNodeInfo tool)
            {
                //先移除当前模块下的参数
                Project.Ins.FlowInfos[SelectedIndex].VarModule.RemoveAll((c) => c.ModuleName == tool.NodeName);


                flowEView.flowEditorScrollViewer.Items.RemoveAt(index);
                Project.Ins.FlowInfos[SelectedIndex].FlowNodes.Remove(tool);
            }
        }

        private void Disable_Click(object sender, RoutedEventArgs e)
        {
            var node = flowEView.flowEditorScrollViewer.SelectedValue;
            if (node == null) return;
            if (node is FlowNodeInfo tool)
            {
                tool.Enable = !tool.Enable;
            }
        }

        private void StopRun_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedIndex <= -1) return;
            Project.Ins.Stop(SelectedIndex);
        }

        private void CyclicRun_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UpdateListBox(int index)
        {
            //清理子项
            flowEView.flowEditorScrollViewer.Items.Clear();
            //【1】获取当前流程对应的模块集合
            List<FlowNodeInfo> nodeList = Project.Ins.FlowInfos[index].FlowNodes;

            //【2】循环处理模块集合，将模块工具添加到流程编辑界面中
            foreach (var key in nodeList)
            {
                //【5】创建listBioxItem控件，并引用资源的FlowNode样式
                ListBoxItem listBoxItem = new();
                listBoxItem.Style = (Style)(flowEView.FindResource("FlowNode"));
                listBoxItem.Content = key;
                //【5】绑定控件的双击事件
                listBoxItem.MouseDoubleClick += (s, e) =>
                {
                    e.Handled = true;
                    key.Plugin.RunWindow();
                };
                //【6】添加到listBox中
                flowEView.flowEditorScrollViewer.Items.Add(listBoxItem);
            }
        }


        #endregion

    }
}
