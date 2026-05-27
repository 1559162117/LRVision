using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Assets
{
    [TemplatePart(Name = "PART_TextBox", Type = typeof(TextBox))]
    [TemplatePart(Name = "PART_IncreaseButton", Type = typeof(RepeatButton))]
    [TemplatePart(Name = "PART_DecreaseButton", Type = typeof(RepeatButton))]
    public class NumericUpDown : Control
    {
        // 依赖属性
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValue));

        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register("Minimum", typeof(double), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(double.MinValue, OnMinimumMaximumChanged));

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register("Maximum", typeof(double), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(double.MaxValue, OnMinimumMaximumChanged));

        public static readonly DependencyProperty IncrementProperty =
            DependencyProperty.Register("Increment", typeof(double), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(1.0));

        public static readonly DependencyProperty DecimalPlacesProperty =
            DependencyProperty.Register("DecimalPlaces", typeof(int), typeof(NumericUpDown),
                new FrameworkPropertyMetadata(0, OnDecimalPlacesChanged));


        // Using a DependencyProperty as the backing store for IsReadOnly.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsReadOnlyProperty =
            DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(NumericUpDown), new PropertyMetadata(false));


        // CLR 属性包装

        public bool IsReadOnly
        {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set { SetValue(IsReadOnlyProperty, value); }
        }

        public double Value
        {
            get => (double)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public double Minimum
        {
            get => (double)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        public double Maximum
        {
            get => (double)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        public double Increment
        {
            get => (double)GetValue(IncrementProperty);
            set => SetValue(IncrementProperty, value);
        }

        public int DecimalPlaces
        {
            get => (int)GetValue(DecimalPlacesProperty);
            set => SetValue(DecimalPlacesProperty, value);
        }

        // 路由事件
        public static readonly RoutedEvent ValueChangedEvent =
            EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
                typeof(RoutedPropertyChangedEventHandler<double>), typeof(NumericUpDown));

        public event RoutedPropertyChangedEventHandler<double> ValueChanged
        {
            add => AddHandler(ValueChangedEvent, value);
            remove => RemoveHandler(ValueChangedEvent, value);
        }

        // 模板部件
        private TextBox _textBox;
        private RepeatButton _increaseButton;
        private RepeatButton _decreaseButton;

        static NumericUpDown()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown),
                new FrameworkPropertyMetadata(typeof(NumericUpDown)));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _textBox = GetTemplateChild("PART_TextBox") as TextBox;
            _increaseButton = GetTemplateChild("PART_IncreaseButton") as RepeatButton;
            _decreaseButton = GetTemplateChild("PART_DecreaseButton") as RepeatButton;

            if (_increaseButton != null)
                _increaseButton.Click += IncreaseButton_Click;

            if (_decreaseButton != null)
                _decreaseButton.Click += DecreaseButton_Click;

            if (_textBox != null)
            {
                _textBox.LostFocus += TextBox_LostFocus;
                _textBox.PreviewKeyDown += TextBox_PreviewKeyDown;
                UpdateTextBox();
            }
        }

        private void IncreaseButton_Click(object sender, RoutedEventArgs e) => ChangeValue(Increment);
        private void DecreaseButton_Click(object sender, RoutedEventArgs e) => ChangeValue(-Increment);

        private void ChangeValue(double delta)
        {
            double newValue = Value + delta;
            Value = Math.Max(Minimum, Math.Min(Maximum, newValue));
        }

        private static object CoerceValue(DependencyObject d, object baseValue)
        {
            var control = (NumericUpDown)d;
            double value = (double)baseValue;
            return Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (NumericUpDown)d;
            control.UpdateTextBox();

            var args = new RoutedPropertyChangedEventArgs<double>((double)e.OldValue, (double)e.NewValue)
            {
                RoutedEvent = ValueChangedEvent
            };
            control.RaiseEvent(args);
        }

        private static void OnMinimumMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            d.CoerceValue(ValueProperty);
        }

        private static void OnDecimalPlacesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (NumericUpDown)d;
            control.UpdateTextBox();
        }


       
        private void UpdateTextBox()
        {
            if (_textBox == null) return;
            _textBox.Text = Value.ToString($"F{DecimalPlaces}");
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (TryParseValue(_textBox.Text, out double val))
            {
                Value = val; // CoerceValue 会自动限制范围
            }
            else
            {
                // 无效输入恢复为当前 Value 的格式化文本
                UpdateTextBox();
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Up)
            {
                ChangeValue(Increment);
                e.Handled = true;
            }
            else if (e.Key == Key.Down)
            {
                ChangeValue(-Increment);
                e.Handled = true;
            }
            else if (e.Key == Key.Enter)
            {
                // 回车时提交输入
                if (TryParseValue(_textBox.Text, out double val))
                    Value = val;
                else
                    UpdateTextBox();
                e.Handled = true;
                _textBox?.SelectAll();
            }
        }

        private bool TryParseValue(string text, out double result)
        {
            return double.TryParse(text, out result);
        }
    }
}
