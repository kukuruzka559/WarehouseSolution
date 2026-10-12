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

namespace WarehouseApp.Windows
{
    public partial class FindReplaceWindow : Window
    {
        public FindReplaceWindow() { InitializeComponent(); }
        private void Find_Click(object sender, RoutedEventArgs e) =>
            MessageBox.Show($"Поиск: {txtFind.Text}");
        private void Replace_Click(object sender, RoutedEventArgs e) =>
            MessageBox.Show($"Замена «{txtFind.Text}» → «{txtRep.Text}»");
    }
}
