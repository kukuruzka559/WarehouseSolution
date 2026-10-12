using System;
using System.Collections.Generic;
using System.Text;

using System.Windows;
using System.Windows.Controls;

namespace WarehouseApp.Controls
{
    /// <summary>Кнопка с пользовательским маршрутизируемым событием Tap.</summary>
    public class MyButton : Button
    {
        public static readonly RoutedEvent TapEvent = EventManager.RegisterRoutedEvent(
            "Tap", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(MyButton));

        public event RoutedEventHandler Tap
        {
            add { AddHandler(TapEvent, value); }
            remove { RemoveHandler(TapEvent, value); }
        }

        protected override void OnClick()
        {
            base.OnClick();
            RaiseEvent(new RoutedEventArgs(TapEvent, this));
        }
    }
}