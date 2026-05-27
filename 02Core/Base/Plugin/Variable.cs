using MvCameraControl;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace Base
{
    /// <summary>
    /// 数据变量类
    /// </summary>
   
    public class Variable
    {
        /// <summary>模块名称 </summary>
        public string ModuleName { get; set; } // 模块名称
        /// <summary>模块编号 </summary>
        public int ModuleIndex { get; set; } // 模块编号
        /// <summary>变量类别</summary>
        public VariableKind VarKind { get; set; } // 变量类别
        /// <summary>变量类型 </summary>
        public VariableType VarType { get; set; } // 变量类型
        /// <summary>变量作用域 </summary>
        public VariableScope VarScope { get; set; } // 变量作用域
        /// <summary>变量名称 </summary>
        public string VarName { get; set; } // 变量名称
        /// <summary>变量值</summary>
        [JsonIgnore]
        public object VarValue { get; set; } // 变量值
        /// <summary>变量初始值</summary>
        //[JsonIgnore]
        // public object VarInitValue { get; set; } // 变量初始化值
        /// <summary>变量数量</summary>
        public int VarNum { get; set; } // 变量的个数
        /// <summary>备注 </summary>
        public string VarRemark { get; set; } // 变量备注

        /// <summary>
        /// 全参构造函数
        /// </summary>
        /// <param name="moduleName">模块名称</param>
        /// <param name="moduleIndex">模块编号</param>
        /// <param name="varKind">变量类别(SINGLE/LIST)</param>
        /// <param name="varType">变量类型</param>
        /// <param name="varScope">全局/系统</param>
        /// <param name="varValue">变量值</param>
        /// <param name="varInitValue">变量初始值</param>
        /// <param name="varNum">变量数量</param>
        /// <param name="varRemark">备注</param>
        public Variable(string moduleName, int moduleIndex, VariableKind varKind, VariableType varType, VariableScope varScope, string varName, object varValue, string varRemark, int varNum = 1)
        {
            ModuleName = moduleName;
            ModuleIndex = moduleIndex;
            VarKind = varKind;
            VarType = varType;
            VarScope = varScope;
            VarName = varName;
            VarValue = varValue;
            VarNum = varNum;
            VarRemark = varRemark;
        }


        public Variable(string moduleName, VariableKind varKind, VariableType varType, string varName, object varValue, string varRemark, int varNum = 1)
        {
            ModuleName = moduleName;
            VarKind = varKind;
            VarType = varType;
            VarName = varName;
            VarValue = varValue;
            VarNum = varNum;
            VarRemark = varRemark;
        }


        public Variable(string moduleName, int moduleIndex, VariableType varType, string varName, object varValue, int varNum = 1)
        {
            ModuleName = moduleName;
            ModuleIndex = moduleIndex;
            VarKind = VariableKind.SINGLE;
            VarType = varType;
            VarScope = VariableScope.GLOBAL;
            VarName = varName;
            VarValue = varValue;
            VarNum = varNum;
            VarRemark = string.Empty;
        }
        /// <summary>
        /// 对单个变量类型数据初始化值
        /// </summary>
        /// <param name="moduleName"></param>
        /// <param name="varType"></param>
        /// <param name="initValue"></param>
        public void InitValue(string moduleName, VariableType varType, string initValue)
        {
            try
            {
                switch (varType)
                {
                    case VariableType.Short:
                        VarValue = short.Parse(initValue);
                        break;
                    case VariableType.Int:
                        VarValue = int.Parse(initValue);
                        break;
                    case VariableType.Bool:
                        VarValue = bool.Parse(initValue);
                        break;
                    case VariableType.Float:
                        VarValue = float.Parse(initValue);
                        break;
                    case VariableType.Double:
                        VarValue = double.Parse(initValue);
                        break;
                    case VariableType.String:
                        VarValue = initValue;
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
        /// 根据变量名称更新变量值
        /// </summary>
        /// <param name="varList"></param>
        /// <param name="varName"></param>
        /// <param name="listValue"></param>
        public static void SetVarList(List<Variable> varList, string varName, object listValue, int varNum = 1)
        {
            // 查变量是否存在
            int index = varList.FindIndex(e => e.VarName.ToUpper() == varName.Trim().ToUpper());
            if (index > -1)
            {
                Variable var = varList[index];
                var.VarValue = listValue;
                var.VarNum = varNum;
            }
        }

        /// <summary>
        /// 添加参数到集合
        /// </summary>
        /// <param name="varList"></param>
        /// <param name="varType"></param>
        /// <param name="varName"></param>
        /// <param name="varValue"></param>
        public static void AddVarList(List<Variable> varList, string nodelName, VariableType varType, string varName, object varValue, int varNum = 1)
        {
            //先判断是否存在，存在就不用添加
            bool exist = varList.Exists(c => c.VarName == varName);
            if (!exist)
            {
                varList.Add(new Variable(nodelName, 0, varType, varName, varValue, varNum));
            }

        }


        public void SetVarList(List<Variable> varList, Variable var)
        {
            int index = varList.FindIndex(e => e.VarName.ToUpper() == var.VarName.Trim().ToUpper() &&
                    e.ModuleName == var.ModuleName);
            if (index > -1)
            {
                varList[index] = var;
            }
            else
            {
                varList.Add(var);
            }
        }

        [JsonConstructor]
        public Variable()
        {

        }

        //[OnDeserialized()] //反序列化之后
        //internal void OnDeserializedMethod(StreamingContext context)
        //{

        //}


    }


    /// <summary>
    /// 变量作用域（全局变量/系统变量）
    /// </summary>
    public enum VariableScope
    {
        GLOBAL, // 全局变量，没有进行持久化
        SYSTEM  // 系统变量，需要进行保存
    }

    /// <summary>变量类型 </summary>
    public enum VariableType
    {
        Short,
        Int,
        Bool,
        Float,
        Double,
        String,
        IntList,
        BoolList,
        FloatList,
        StringList,
        DoubleList,
        HImage,
        ROI_Param,
        HObject
    }

    /// <summary>变量种类（单个/集合）</summary>
    public enum VariableKind
    {
        SINGLE, // 单个数据
        LIST // 集合
    }

    /// <summary>
    /// 变量名称常量定义类
    /// </summary>
    public static class ConstVar
    {
        public const string Image = "Image";
    }
}
