using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using System.ComponentModel;

namespace IT.Store.Behaviors
{
    public class SearchBehavior : Behavior<FrameworkElement>
    {
        public static readonly DependencyProperty PopupProperty =
            DependencyProperty.RegisterAttached("Popup", typeof(Popup), typeof(SearchBehavior),
                                                new PropertyMetadata(null, OnPopupChanged));

        public static Popup GetPopup(DependencyObject obj) => (Popup)obj.GetValue(PopupProperty);

        public static void SetPopup(DependencyObject obj, Popup value) => obj.SetValue(PopupProperty, value);

        private static void OnPopupChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // 设计器里不跑逻辑
            if (DesignerProperties.GetIsInDesignMode(d)) return;
            var behavior = (SearchBehavior)d;
            behavior._popup = e.NewValue as Popup;
        }

        private Popup _popup;

        protected override void OnAttached()
        {
            base.OnAttached();
            // 立即读一次，防止 XAML 绑定还没生效
            _popup = GetPopup(AssociatedObject);
            if (_popup == null)              // ← 在这里打断点，看看到底是谁为 null
                throw new InvalidOperationException("SearchBehavior.Popup 未赋值！");

            AssociatedObject.GotKeyboardFocus += OnGotKeyboardFocus;
        }

        private void OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (_popup == null) return;
            Dispatcher.BeginInvoke(() => _popup.IsOpen = true, DispatcherPriority.Render);
        }

        protected override void OnDetaching()
        {
            AssociatedObject.GotKeyboardFocus -= OnGotKeyboardFocus;
            base.OnDetaching();
        }
    }

    public static class VisualHelper
    {
        public static T FindChild<T>(this DependencyObject parent, string childName = null)
            where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t && (childName == null || (child as FrameworkElement)?.Name == childName))
                    return t;

                var result = child.FindChild<T>(childName);
                if (result != null) return result;
            }
            return null;
        }
    }
}