using Base;
using EventMgrLib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace DialogView
{
    public class VarLinkViewModel : BaseNotifyPropertyChanged
    {

        #region Singleton

        private static VarLinkViewModel _instance;

        private VarLinkViewModel()
        {
            EventMgr.Ins.GetEvent<OpenVarLinkViewEvent>().Subscribe(OnOpenVarLinkView);
            ConfirmCommand = new BaseCommand(OnConfirm);
        }



        public static VarLinkViewModel Ins
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new();
                }
                return _instance;
            }
        }

        #endregion



        #region field

        FlowInfo currentFlow;//当前流程
        VarLinkView varLinkView;
        OpenVarLinkParam openVarLinkParam;
        ComfirmVarlinkParam comfirmParam=new();
        #endregion


        #region Prop
        public ObservableCollection<string> NodeNameList { set; get; } = new();

        private int _NodeNameIndex;

        public int NodeNameIndex
        {
            get { return _NodeNameIndex; }
            set
            {
                Set(ref _NodeNameIndex, value, OnSelectNodeName);

            }
        }

        private int _VarIndex;

        public int VarIndex
        {
            get { return _VarIndex; }
            set { _VarIndex = value; OnPropertyChanged(); }
        }




        public ObservableCollection<Variable> VariableList { set; get; } = new();


        public ICommand ConfirmCommand { set; get; }

        #endregion




        private void OnOpenVarLinkView(OpenVarLinkParam param)
        {
            openVarLinkParam = param;
            //获取当前模块的流程名称
            currentFlow = Project.Ins.FlowInfos.Find(c => c.FlowName == openVarLinkParam.FlowName);
            //获取当前模块的索引之上的所有节点
            int index = currentFlow.FlowNodes.FindIndex(c => c.NodeName == openVarLinkParam.NodeName);
            NodeNameList.Clear();
            for (int i = 0; i < index; i++)
            {
                NodeNameList.Add(currentFlow.FlowNodes[i].NodeName);
            }
            NodeNameIndex = -1;
            varLinkView = new();
            varLinkView.DataContext = this;
            varLinkView.ShowDialog();
        }




        private void OnConfirm(object obj)
        {
            if (VarIndex <= -1) return;

            comfirmParam.LinkName = openVarLinkParam.LinkName;
            comfirmParam.NodeName = VariableList[VarIndex].ModuleName;
            comfirmParam.VarName = VariableList[VarIndex].VarName;

            varLinkView.Close();
            EventMgr.Ins.GetEvent<ComfirmVarlinkEvent>().Publish(comfirmParam);
        }

        private void OnSelectNodeName()
        {
            VariableList.Clear();
            if (NodeNameIndex <= -1) return;

            //开始更新对应节点名称下的参数（类型需保持一致）

            var res = currentFlow.VarModule.FindAll(c => c.ModuleName == NodeNameList[NodeNameIndex] && c.VarType == openVarLinkParam.VariableType);

            if (res == null) return;
            for (int i = 0; i < res.Count(); i++)
            {
                VariableList.Add(res[i]);
            }
        }
    }
}
