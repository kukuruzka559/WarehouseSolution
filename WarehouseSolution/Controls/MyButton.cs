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
        // 1. РЕГИСТРАЦИЯ СОБЫТИЯ
        public static readonly RoutedEvent CustomClickEvent = EventManager.RegisterRoutedEvent(
            "CustomClick", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(MyButton));

        // 2. ОБЁРТКА (чтобы можно было писать CustomClick="..." в XAML)
        public event RoutedEventHandler CustomClick
        {
            add { AddHandler(CustomClickEvent, value); }
            remove { RemoveHandler(CustomClickEvent, value); }
        }

        // 3. ВЫЗОВ
        protected override void OnClick()
        {
            base.OnClick(); // Вызываем обычный клик
            RaiseEvent(new RoutedEventArgs(CustomClickEvent, this)); // Выстреливаем наше событие
        }
    }
}