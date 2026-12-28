using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace WarehouseApp
{
    public static class MyCommands
    {
        public static readonly RoutedUICommand AddProductCommand =
            new RoutedUICommand("Добавить товар", "AddProduct", typeof(MyCommands),
                new InputGestureCollection { new KeyGesture(Key.N, ModifierKeys.Control) });

        public static readonly RoutedUICommand ExportCommand =
            new RoutedUICommand("Экспорт", "Export", typeof(MyCommands),
                new InputGestureCollection { new KeyGesture(Key.E, ModifierKeys.Control) });

        public static readonly RoutedUICommand ShowChartsCommand =
            new RoutedUICommand("Диаграммы", "ShowCharts", typeof(MyCommands));

        public static readonly RoutedUICommand FullScreenCommand =
            new RoutedUICommand("FullScreen", "FullScreen", typeof(MyCommands),
                new InputGestureCollection { new KeyGesture(Key.F11) });

        public static readonly RoutedUICommand ImportCommand =
            new RoutedUICommand("Импорт", "Import", typeof(MyCommands),
                new InputGestureCollection { new KeyGesture(Key.I, ModifierKeys.Control) });
    }
}
