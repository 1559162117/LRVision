using EventMgrLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{





    public class OpenVarLinkViewEvent : PubSubEvent<OpenVarLinkParam>
    {
    }

    /// <summary>打开链接变量窗口时，需下传的参数 </summary>
    public class OpenVarLinkParam
    {
        /// <summary>流程名称</summary>
        public string FlowName { get; set; }
        /// <summary>节点名称 </summary>
        public string NodeName { get; set; }
        /// <summary>变量类型</summary>
        public VariableType VariableType { get; set; }
        /// <summary>链接的名称(名称格式：节点名称_变量名称)</summary>
        public string LinkName { set; get; }  
    }

    public class ComfirmVarlinkEvent : PubSubEvent<ComfirmVarlinkParam>
    {



    }

    public class ComfirmVarlinkParam
    {
        /// <summary>变量名称 </summary>
        public string VarName { get; set; }

        /// <summary> 链接的变量名</summary>
        public string LinkName { get; set; }

        /// <summary>节点名称</summary>
        public string NodeName { get; set; }


    }
}
