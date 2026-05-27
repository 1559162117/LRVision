using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Assets
{
    /// <summary>TextBox数据验证行为类 </summary>
    public class RangeValidationBehavior : Behavior<TextBox>
    {
        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register(nameof(MinValue), typeof(float),
            typeof(RangeValidationBehavior), new PropertyMetadata(1f));

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register(nameof(MaxValue), typeof(float),
            typeof(RangeValidationBehavior), new PropertyMetadata(100f));

        public static readonly DependencyProperty NumericTypeProperty =
         DependencyProperty.Register(nameof(NumericType), typeof(NumericType),
         typeof(RangeValidationBehavior), new PropertyMetadata(NumericType.Int));



        public static readonly DependencyProperty AllowNegativeProperty =
       DependencyProperty.Register(nameof(AllowNegative), typeof(bool),
       typeof(RangeValidationBehavior), new PropertyMetadata(false));

        public static readonly DependencyProperty DecimalPlacesProperty =
            DependencyProperty.Register(nameof(DecimalPlaces), typeof(int),
            typeof(RangeValidationBehavior), new PropertyMetadata(2));


        public NumericType NumericType
        {
            get => (NumericType)GetValue(NumericTypeProperty);
            set => SetValue(NumericTypeProperty, value);
        }

        public float MinValue
        {
            get => (float)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }

        public float MaxValue
        {
            get => (float)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        public bool AllowNegative
        {
            get => (bool)GetValue(AllowNegativeProperty);
            set => SetValue(AllowNegativeProperty, value);
        }

        public int DecimalPlaces
        {
            get => (int)GetValue(DecimalPlacesProperty);
            set => SetValue(DecimalPlacesProperty, value);
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            AssociatedObject.PreviewKeyDown += OnPreviewKeyDown;
            AssociatedObject.LostFocus += OnLostFocus;
            AssociatedObject.TextChanged += OnTextChanged;
            // 阻止输入法
            InputMethod.SetIsInputMethodEnabled(AssociatedObject, false);
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.PreviewKeyDown -= OnPreviewKeyDown;
            AssociatedObject.LostFocus -= OnLostFocus;
            AssociatedObject.TextChanged -= OnTextChanged;


        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            // 允许的控制键
            if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Left || e.Key == Key.Right)
                return;

            // 阻止空格键
            if (e.Key == Key.Space)
            {
                e.Handled = true;
                return;
            }
            // 处理负号
            if (e.Key == Key.OemMinus || e.Key == Key.Subtract)
            {
                if (AllowNegative && CanAddMinusSign())
                {
                    e.Handled = false;
                    return;
                }
                e.Handled = true;
                return;
            }

            // 处理小数点（仅 Float 类型）
            if ((e.Key == Key.OemPeriod || e.Key == Key.Decimal) && NumericType == NumericType.Float)
            {
                if (CanAddDecimalPoint())
                {
                    e.Handled = false;
                    return;
                }
                e.Handled = true;
                return;
            }



            // 阻止其他非数字键（包括小键盘）
            bool isNumberKey = (e.Key >= Key.D0 && e.Key <= Key.D9) ||
                              (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9);

            if (!isNumberKey)
            {
                e.Handled = true;
                return;
            }

            var res = AssociatedObject.Text.Split(".");
            if (res.Length >= 2 && res[1].Length >= DecimalPlaces)
            {
                e.Handled = true;
                return;
            }

        }



        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            // 实时验证（可选，为性能考虑可以只在 LostFocus 时验证）
            // ValidateRange();
        }



        private void OnLostFocus(object sender, RoutedEventArgs e)
        {


            if (double.TryParse(AssociatedObject.Text, out double value))
            {
                // 范围限制
                if (value < MinValue)
                    value = MinValue;
                if (value > MaxValue)
                    value = MaxValue;

                // 格式化
                if (NumericType == NumericType.Int)
                {
                    AssociatedObject.Text = ((int)value).ToString();
                }
                else
                {
                    AssociatedObject.Text = value.ToString($"F{DecimalPlaces}");
                }
            }
            else
            {
                AssociatedObject.Text = MinValue.ToString();
            }


        }

        private bool CanAddMinusSign()
        {
            string text = AssociatedObject.Text;
            int selectionStart = AssociatedObject.SelectionStart;
            int selectionLength = AssociatedObject.SelectionLength;

            // 如果选中了全部文本，可以添加负号
            if (selectionLength == text.Length)
                return true;

            // 如果光标在开头且没有负号
            if (selectionStart == 0 && !text.StartsWith("-"))
                return true;

            return false;
        }

        private bool CanAddDecimalPoint()
        {
            string text = AssociatedObject.Text;
            int selectionStart = AssociatedObject.SelectionStart;
            int selectionLength = AssociatedObject.SelectionLength;

            // 如果选中了全部文本，可以添加小数点
            if (selectionLength == text.Length)
                return true;

            // 检查是否已存在小数点
            string textWithoutSelection = selectionLength > 0
                ? text.Remove(selectionStart, selectionLength)
                : text;

            return !textWithoutSelection.Contains(".");
        }

    }

    public enum NumericType
    {
        Int,
        Float
    }
}
