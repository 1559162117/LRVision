using Base;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    public class HalconHelper
    {

        #region ROI操作

        /// <summary>创建ROI</summary>
        public static void CreateROI(ref HDrawingObject roi, HWindow hWindow, DrawShape shape, double imageHeight, double imageWidth)
        {

            switch (shape)
            {
                case DrawShape.Circle:
                    //获取图像中心点
                    double row = imageHeight / 2.0;
                    double col = imageWidth / 2.0;
                    //计算半径
                    double radius = Math.Min(row, col) / 2.0;
                    roi = HDrawingObject.CreateDrawingObject(
                  HDrawingObject.HDrawingObjectType.CIRCLE,
                  row, col, radius);
                    break;
                case DrawShape.Rectangle1:
                    // 这里在图像中心创建一个初始大小为图像 1/4 的矩形
                    double row1 = imageHeight * 0.25;
                    double col1 = imageWidth * 0.25;
                    double row2 = imageHeight * 0.75;
                    double col2 = imageWidth * 0.75;
                    roi = HDrawingObject.CreateDrawingObject(
                   HDrawingObject.HDrawingObjectType.RECTANGLE1,
                   row1, col1, row2, col2);
                    break;
                default:
                    return;
            }
            //设置显示的ROI样式
            roi.SetDrawingObjectParams("color", "red");
            roi.SetDrawingObjectParams("line_width", 1);
            // 将 DrawingObject 附加到 Halcon 窗口中
            hWindow.AttachDrawingObjectToWindow(roi);

        }

        /// <summary>获取ROI参数并显示到HWindow上 </summary>
        public static bool GenROIShapeAndDisp(HDrawingObject roi, HWindow hWindow, ref ROI_Param rOI_Param)
        {
            if (roi.ID == 0 || hWindow == null)
                return false;

            try
            {
                // 在窗口中高亮显示 ROI 区域（可选，演示效果）
               hWindow.SetColor("blue");
               hWindow.SetLineWidth(1);
               hWindow.SetDraw("margin");

                //  动态查询：通过GetDrawingObjectParams算子获取ROI类型
                string objType = roi.GetDrawingObjectParams("type"); // 返回类似"CIRCLE"的字符串
                if (objType.Equals("RECTANGLE1", StringComparison.OrdinalIgnoreCase))
                {
                    // 获取当前 ROI 的参数
                    // 对于 RECTANGLE2 类型，参数依次为: 中心行, 中心列, 角度, 半宽, 半高
                    HTuple parameters = roi.GetDrawingObjectParams(
                        new HTuple("row1", "column1", "row2", "column2"));
                    rOI_Param.DrawShape = DrawShape.Rectangle1;
                    rOI_Param.Param1 = parameters[0].D;      // 左上行坐标
                    rOI_Param.Param2 = parameters[1].D;      // 左上列坐标
                    rOI_Param.Param3 = parameters[2].D;      // 右下行坐标
                    rOI_Param.Param4 = parameters[3].D;      // 右下列坐标

                    hWindow.DispRectangle1(rOI_Param.Param1, rOI_Param.Param2, rOI_Param.Param3, rOI_Param.Param4);
                }
                else if (objType.Equals("CIRCLE", StringComparison.OrdinalIgnoreCase))
                {
                    // 获取当前 ROI 的参数
                    // 对于 RECTANGLE2 类型，参数依次为: 中心行, 中心列, 角度, 半宽, 半高
                    HTuple parameters = roi.GetDrawingObjectParams(
                        new HTuple("row", "column", "radius"));
                    rOI_Param.DrawShape = DrawShape.Circle;
                    rOI_Param.Param1 = parameters[0].D;      // 中心行坐标
                    rOI_Param.Param2 = parameters[1].D;      // 中心列坐标
                    rOI_Param.Param3 = parameters[2].D;      // 半径

                    hWindow.DispCircle(rOI_Param.Param1, rOI_Param.Param2, rOI_Param.Param3);
                }
                else
                {
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                roi.Dispose();
                roi = null;
            }
        }

        /// <summary>
        /// 清除 ROI 的辅助方法
        /// </summary>
        public static void ClearROI(HDrawingObject roi, HWindow hWindow)
        {
            if (roi.ID != 0 && hWindow != null)
            {
                // 从窗口中移除 DrawingObject
                hWindow.DetachDrawingObjectFromWindow(roi);
                // 释放对象
                roi.Dispose();
                roi = null;
            }

        }




        #endregion


    }
}
