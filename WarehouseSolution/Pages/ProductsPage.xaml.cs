using System;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WarehouseApp.Windows;

namespace WarehouseApp.Pages
{
    public partial class ProductsPage : Page
    {
        Point _dragStart;

        public ProductsPage()
        {
            InitializeComponent();

            // Маршрутизация событий: туннельное + пузырьковое
            PreviewMouseDown += (s, e) =>
                Console.WriteLine("[Tunnel] ProductsPage.PreviewMouseDown");
            MouseDown += (s, e) =>
                Console.WriteLine("[Bubble] ProductsPage.MouseDown");

            // Демо-данные
            lstProducts.Items.Add("Клавиатура, 10 шт., 1500");
            lstProducts.Items.Add("Мышь, 25 шт., 800");
            lstProducts.Items.Add("Монитор 24, 5 шт., 15000");
            lstProducts.Items.Add("Кабель HDMI, 50 шт., 300");
        }

        public void AddNewProduct()
        {
            var dlg = new ProductEditWindow { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
                lstProducts.Items.Add(dlg.ResultText);
        }

        private void Add_Click(object sender, RoutedEventArgs e) => AddNewProduct();

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (lstProducts.SelectedItem != null)
                lstProducts.Items.Remove(lstProducts.SelectedItem);
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (lstProducts.SelectedItem is string s)
            {
                var dlg = new ProductEditWindow(s) { Owner = Window.GetWindow(this) };
                if (dlg.ShowDialog() == true)
                {
                    int i = lstProducts.SelectedIndex;
                    lstProducts.Items[i] = dlg.ResultText;
                }
            }
        }

        private void List_DoubleClick(object sender, MouseButtonEventArgs e) => Edit_Click(sender, e);

        // Прямой вызов команды
        private void DirectExport_Click(object sender, RoutedEventArgs e)
            => MyCommands.ExportCommand.Execute(null, this);

        // Drag&Drop
        private void List_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
            => _dragStart = e.GetPosition(null);

        private void List_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            var pos = e.GetPosition(null);
            if (Math.Abs(pos.X - _dragStart.X) < 5 &&
                Math.Abs(pos.Y - _dragStart.Y) < 5) return;
            if (lstProducts.SelectedItem is string s)
                DragDrop.DoDragDrop(lstProducts, s, DragDropEffects.Move);
        }

        private void List_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
                lstProducts.Items.Add(e.Data.GetData(DataFormats.Text));
        }

        private void Basket_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text) &&
                lstProducts.SelectedItem != null)
            {
                lstProducts.Items.Remove(lstProducts.SelectedItem);
                MessageBox.Show("Товар перемещён в корзину!", "Drag&Drop");
            }
        }

        // Thumb
        private void Thumb_DragDelta(object sender,
            System.Windows.Controls.Primitives.DragDeltaEventArgs e)
        {
            if (thumb.Margin.Left + e.HorizontalChange >= 0)
            {
                var m = thumb.Margin;
                m.Left += e.HorizontalChange;
                thumb.Margin = m;
            }
        }

        // Popup
        private void PopupBtn_Click(object sender, RoutedEventArgs e)
            => popup.IsOpen = !popup.IsOpen;
    }
}
