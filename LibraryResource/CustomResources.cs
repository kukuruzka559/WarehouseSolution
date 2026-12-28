using System;
using System.Collections.Generic;
using System.Text;

using System.Windows;
using System.Windows.Controls;

namespace LibraryResource
{
    public class CustomResources : Control
    {
        // ComponentResourceKey, чтобы ключи из библиотеки
        // не конфликтовали с ключами основного проекта
        public static readonly ComponentResourceKey HeaderBrushKey =
            new ComponentResourceKey(typeof(CustomResources), "HeaderBrush");
        public static readonly ComponentResourceKey PanelBrushKey =
            new ComponentResourceKey(typeof(CustomResources), "PanelBrush");

        public static bool UseAlternative = false;

        public static ComponentResourceKey PanelBrushSwitchKey
        {
            get
            {
                return UseAlternative
                    ? new ComponentResourceKey(typeof(CustomResources), "PanelBrushAlt")
                    : new ComponentResourceKey(typeof(CustomResources), "PanelBrush");
            }
        }
    }
}
