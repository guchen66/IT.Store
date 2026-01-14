using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows;
using System.Windows.Data;

namespace IT.Store.Behaviors
{
    /// <summary>
    /// 图片装饰器类，用于在图片上叠加UI元素（如按钮）
    /// 继承自 <see cref="Adorner"/>，可以在不影响原有布局的情况下添加视觉元素
    /// </summary>
    public class ImageAdorner : Adorner
    {
        // 私有字段：装饰器中要显示的覆盖按钮
        private readonly Button _overlayButton;

        /// <summary>
        /// 构造函数，初始化装饰器
        /// </summary>
        /// <param name="adornedElement">要装饰的UI元素，这里是Image控件</param>
        /// <remarks>
        /// 1. 调用基类构造函数，传递要装饰的元素
        /// 2. 创建覆盖按钮并设置其属性
        /// 3. 将按钮添加到装饰器的视觉树中
        /// </remarks>
        public ImageAdorner(UIElement adornedElement) : base(adornedElement)
        {
            // 创建一个简单的按钮作为覆盖元素
            _overlayButton = new Button
            {
                Content = "点击我",                    // 按钮显示的文本
                Width = 100,                          // 按钮宽度
                Height = 40,                          // 按钮高度
                Background = Brushes.DarkOliveGreen,
                Foreground = Brushes.White,
            };

            // 1. 让按钮继承 DataContext（VM）
            _overlayButton.SetBinding(FrameworkElement.DataContextProperty,
                new Binding { Source = adornedElement, Path = new PropertyPath(FrameworkElement.DataContextProperty) });

            // 2. 把命令绑到 VM 里的 OverlayButtonCommand
            _overlayButton.SetBinding(Button.CommandProperty,
                new Binding("ClickCommand"));
            // 重要：将按钮添加到装饰器的视觉树中
            // 这确保按钮成为装饰器的一部分，能够参与WPF的布局和渲染系统
            AddVisualChild(_overlayButton);
        }

        /// <summary>
        /// 获取装饰器中视觉子元素的数量
        /// </summary>
        /// <returns>返回子元素的数量，这里固定为1（只有一个按钮）</returns>
        /// <remarks>
        /// 这个方法告诉WPF布局系统，此装饰器包含一个子元素
        /// 布局系统会据此调用GetVisualChild方法获取子元素
        /// </remarks>
        protected override int VisualChildrenCount => 1;

        /// <summary>
        /// 根据索引获取装饰器中的视觉子元素
        /// </summary>
        /// <param name="index">子元素的索引，从0开始</param>
        /// <returns>指定索引处的视觉子元素</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// 当索引不为0时抛出异常，因为此装饰器只有一个子元素
        /// </exception>
        /// <remarks>
        /// WPF布局系统通过这个方法获取装饰器的子元素进行测量和排列
        /// </remarks>
        protected override Visual GetVisualChild(int index)
        {
            // 参数验证：由于只有一个子元素，索引必须为0
            if (index != 0) throw new ArgumentOutOfRangeException(nameof(index));

            // 返回唯一的子元素——覆盖按钮
            return _overlayButton;
        }

        /// <summary>
        /// 测量阶段：确定装饰器及其子元素所需的大小
        /// </summary>
        /// <param name="constraint">父元素提供的可用空间约束</param>
        /// <returns>装饰器所需的大小</returns>
        /// <remarks>
        /// 布局过程分为两个阶段：
        /// 1. 测量阶段（Measure）：确定元素所需大小
        /// 2. 排列阶段（Arrange）：为元素分配实际大小和位置
        ///
        /// 这里我们测量子按钮，并返回它的期望大小
        /// 注意：装饰器本身的大小通常由被装饰元素决定
        /// </remarks>
        protected override Size MeasureOverride(Size constraint)
        {
            // 测量子按钮，传入约束条件
            // 这会让按钮计算自己在给定约束下的期望大小
            _overlayButton.Measure(constraint);

            // 返回子按钮的期望大小作为装饰器的测量结果
            return _overlayButton.DesiredSize;
        }

        /// <summary>
        /// 按钮的具体位置
        /// </summary>
        /// <param name="finalSize"></param>
        /// <returns></returns>
        protected override Size ArrangeOverride(Size finalSize)
        {
            // 1. 被装饰元素现在是 Border
            var border = AdornedElement as Border;
            if (border == null) return base.ArrangeOverride(finalSize);

            // 2. 构造 Border 的客户区矩形（左上角 0,0，大小就是 ActualSize）
            var borderRect = new Rect(0, 0, border.ActualWidth, border.ActualHeight);

            // 3. 把它从 Border 坐标系 -> 装饰器坐标系
            var transform = border.TransformToVisual(this);
            var borderInAdorner = transform.TransformBounds(borderRect);

            // 4. 按钮 desired 大小
            double bw = _overlayButton.DesiredSize.Width;
            double bh = _overlayButton.DesiredSize.Height;

            // 5. 放到 border 可视区域的左下角
            double left = borderInAdorner.Left + 10;
            double top = borderInAdorner.Bottom - bh - 10;

            _overlayButton.Arrange(new Rect(left, top, bw, bh));
            return finalSize;
        }
    }
}