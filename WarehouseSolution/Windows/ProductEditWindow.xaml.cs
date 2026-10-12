using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using System.Windows;

namespace WarehouseApp.Windows
{
    public partial class ProductEditWindow : Window
    {
        public string ResultText { get; private set; } = "";

        public ProductEditWindow() { InitializeComponent(); }

        public ProductEditWindow(string initial) : this()
        {
            var parts = initial.Split(',');
            if (parts.Length >= 1) txtName.Text = parts[0].Trim();
            if (parts.Length >= 2) txtQty.Text = parts[1].Replace("шт.", "").Trim();
            if (parts.Length >= 3) txtPrice.Text = parts[2].Replace("₽", "").Trim();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            ResultText = $"{txtName.Text}, {txtQty.Text} шт., {txtPrice.Text}";
            DialogResult = true;
        }
    }
}
