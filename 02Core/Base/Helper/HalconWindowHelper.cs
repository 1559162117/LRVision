using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Base
{
    public class HalconWindowHelper
    {
        /// <summary>
        /// 手动设置图像自适应显示（居中 + 保持比例）
        /// </summary>
        public static void SetAdaptiveImagePart(HSmartWindowControlWPF hSmart, HImage image)
        {
            // 1. 获取控件和图像的尺寸
            int cWidth = (int)hSmart.ActualWidth;
            int cHeight = (int)hSmart.ActualHeight;
            image.GetImageSize(out int imgWidth, out int imgHeight);

            // 2. 计算图像完整显示在控件内所需的缩放比例
            double scaleWidth = 1.0 * imgWidth / cWidth;
            double scaleHeight = 1.0 * imgHeight / cHeight;

            double row1, col1, row2, col2;

            if (scaleWidth > scaleHeight)
            {
                // 图像相对更宽，以宽度为基准适配，高度方向需要居中
                double finHeight = cHeight * scaleWidth;
                row1 = -(finHeight - imgHeight) / 2;
                col1 = 0;
                row2 = row1 + finHeight;
                col2 = imgWidth;
            }
            else
            {
                // 图像相对更高，以高度为基准适配，宽度方向需要居中
                double finWidth = cWidth * scaleHeight;
                row1 = 0;
                col1 = -(finWidth - imgWidth) / 2;
                row2 = imgHeight;
                col2 = col1 + finWidth;
            }

            // 3. 应用显示区域并显示图像
            HOperatorSet.SetPart(hSmart.HalconWindow, row1, col1, row2, col2);
            hSmart.HalconWindow.DispObj(image);
        }

    }
}
