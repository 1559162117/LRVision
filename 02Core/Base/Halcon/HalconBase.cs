using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    public enum DrawShape
    {
        None,
        Circle,
        Rectangle1

    }

    /// <summary>
    /// ROI参数
    /// </summary>
    public struct ROI_Param
    {
        public ROI_Param()
        {

        }
        /// <summary>ROI类型</summary>
        public DrawShape DrawShape { set; get; } = DrawShape.None;
        /// <summary>CIRCLE:row;RECTANGLE1:row1</summary>
        public double Param1 { set; get; }
        /// <summary>CIRCLE:column;RECTANGLE1:column1</summary>
        public double Param2 { set; get; }
        /// <summary>CIRCLE:radius;RECTANGLE1:row2</summary>
        public double Param3 { set; get; }
        /// <summary>RECTANGLE1:column1</summary>
        public double Param4 { set; get; }
    }
}
