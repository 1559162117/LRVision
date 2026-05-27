using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Base
{
    /// <summary>
    /// 节点对象信息类
    /// </summary>
    public class FlowNodeInfo : BaseNotifyPropertyChanged
    {
        private string _NodeName;
        private double _CostTime;
        private NodeState _State = NodeState.None;
        private bool _Enable;

        /// <summary>节点运行时间ms</summary>
        public double CostTime
        {
            get => _CostTime;
            set
            {
                _CostTime = value;
                OnPropertyChanged();
            }
        }

        /// <summary>节点计时</summary>
        public Stopwatch Timer { get; set; } = new ();

        /// <summary>节点状态</summary>
        public NodeState State
        {
            get => _State;
            set
            {
                _State = value;
                OnPropertyChanged();
            }
        }

        /// <summary>节点名称(保证这个流程中不重名)</summary>
        public string NodeName
        {
            get => _NodeName;
            set
            {
                _NodeName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>是否启用</summary>
        public bool Enable
        {
            get => _Enable;
            set
            {
                _Enable = value;
                OnPropertyChanged();
            }
        }

        /// <summary>节点ID</summary>
        public int NodeId { get; set; }

        /// <summary>模块关联插件对象</summary>
        public AbstractPlugin Plugin { get; set; }

        /// <summary>节点所属流程名称</summary>
        public string FlowName { get; set; }



        public FlowNodeInfo(string nodeName)
        {
            NodeName = nodeName;
        }

    }

    public enum NodeState
    {
        /// <summary>未运行</summary>
        None = -1,
        /// <summary>执行OK</summary>
        OK = 0,
        /// <summary>执行异常</summary>
        NG = 1,
        /// <summary>开始运行</summary>
        Start = 2,
    }

}