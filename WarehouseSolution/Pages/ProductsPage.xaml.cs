using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WarehouseApp.Models;
using WarehouseApp.Windows;

namespace WarehouseApp.Pages
{
    public partial class ProductsPage : Page
    {
        private readonly DataStore _store = DataStore.Instance;
        private readonly Order _basket = new Order(); // текущий (неоформленный) заказ
        private Point _dragStart;

        public ProductsPage()
        {
            InitializeComponent();
            lstProducts.ItemsSource = _store.Products;
            RefreshBasket();

            // Уровень 1: Сама страница
            this.PreviewMouseDown += (s, e) => LogEvent("Туннель", "Страница (Page)");
            this.MouseDown += (s, e) => LogEvent("Пузырёк", "Страница (Page)");

            // Уровень 2: Главная сетка
            MainGrid.PreviewMouseDown += (s, e) => LogEvent("Туннель", "Главная сетка (Grid)");
            MainGrid.MouseDown += (s, e) => LogEvent("Пузырёк", "Главная сетка (Grid)");

            // Уровень 3: Список товаров (он внутри сетки)
            lstProducts.PreviewMouseDown += (s, e) => LogEvent("Туннель", "Список (ListView)");
            lstProducts.MouseDown += (s, e) => LogEvent("Пузырёк", "Список (ListView)");
        }

        // Метод для вывода в консоль
        private void LogEvent(string phase, string elementName)
        {
            System.Diagnostics.Debug.WriteLine($"[{phase}] {elementName}");
            System.Console.WriteLine($"[{phase}] {elementName}");
        }

        // ============== Вспомогательное ==============
        private void LogStatus(string msg)
        {
            if (Window.GetWindow(this) is MainWindow mw && mw.statusText != null)
                mw.statusText.Content = msg;
        }

        private void RefreshBasket()
        {
            // Превращаем позиции заказа в строки для ListBox
            var lines = _basket.Items
                .Select(i => $"{i.Product.Name} × {i.Quantity} = {i.LineTotal:N0} р.")
                .ToList();
            lstBasket.ItemsSource = lines;
            lblTotal.Text = $"Итого: {_basket.TotalPrice:N0} р.";
        }

        // ============== CRUD товаров ==============
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new ProductEditWindow { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true && dlg.Result != null)
            {
                dlg.Result.Id = _store.NextProductId();
                _store.Products.Add(dlg.Result);
            }
        }

        // Публичный метод — вызывается из MainWindow по команде Ctrl+N
        public void AddNewProduct()
        {
            Add_Click(this, new RoutedEventArgs());
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (lstProducts.SelectedItem is not Product p) return;
            var dlg = new ProductEditWindow(p) { Owner = Window.GetWindow(this) };
            dlg.ShowDialog();
            // ListView обновится сам — Product реализует INotifyPropertyChanged
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (lstProducts.SelectedItem is not Product p) return;

            // Проверяем, не используется ли товар в заказах
            bool usedInOrders = _store.Orders
                .Any(o => o.Items.Any(it => it.Product == p));
            if (usedInOrders)
            {
                MessageBox.Show("Товар используется в существующих заказах, удалить нельзя.");
                return;
            }

            if (MessageBox.Show($"Удалить «{p.Name}»?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _store.Products.Remove(p);
            }
        }

        // ============== Работа с корзиной ==============
        private void AddToBasket_Click(object sender, RoutedEventArgs e)
        {
            if (lstProducts.SelectedItem is not Product p) return;
            TryAddToBasket(p);
        }

        private void TryAddToBasket(Product p)
        {
            if (p.Quantity <= 0)
            {
                MessageBox.Show("Товар закончился на складе.");
                return;
            }

            var dlg = new QuantityDialog(p) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() != true) return;

            // Если такой товар уже есть в корзине — увеличим количество
            var existing = _basket.Items.FirstOrDefault(i => i.Product == p);
            int alreadyInBasket = existing?.Quantity ?? 0;

            if (alreadyInBasket + dlg.Result > p.Quantity)
            {
                MessageBox.Show(
                    $"В корзине уже {alreadyInBasket} шт., на складе {p.Quantity} шт. — не хватает.");
                return;
            }

            if (existing != null)
            {
                existing.Quantity += dlg.Result;
            }
            else
            {
                _basket.AddItem(p, dlg.Result);
            }
            RefreshBasket();
        }

        private void ClearBasket_Click(object sender, RoutedEventArgs e)
        {
            _basket.Items.Clear();
            RefreshBasket();
        }

        private void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_basket.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Сначала добавьте товары.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show("Введите имя клиента.");
                return;
            }

            // Создаём заказ в DataStore
            var order = _store.CreateOrder(txtCustomer.Text.Trim());
            foreach (var item in _basket.Items.ToList())
            {
                order.AddItem(item.Product, item.Quantity);
                // Уменьшаем остаток на складе
                item.Product.Quantity -= item.Quantity;
            }

            // Чистим корзину
            _basket.Items.Clear();
            RefreshBasket();

            MessageBox.Show(
                $"Заказ №{order.Id} оформлен.\nСумма: {order.TotalPrice:N0} р.",
                "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ============== Drag&Drop ==============
        private void List_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
            => _dragStart = e.GetPosition(null);

        private void List_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            var pos = e.GetPosition(null);
            //if (Math.Abs(pos.X - _dragStart.X) < 5 &&
            //    Math.Abs(pos.Y - _dragStart.Y) < 5) return;

            if (lstProducts.SelectedItem is Product p)
                DragDrop.DoDragDrop(lstProducts, p, DragDropEffects.Copy);
        }

        // ============== Двойной клик — в корзину ==============
        private void List_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstProducts.SelectedItem is Product p)
                TryAddToBasket(p);
        }

        // ============== Маршрутизация — событие с уровня ListView ==============
        //private void List_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        //    => LogStatus("[Tunnel] ListView.PreviewMouseDown");

        //private void List_MouseDown(object sender, MouseButtonEventArgs e)
        //    => LogStatus("[Bubble] ListView.MouseDown");





        // ============== Drag&Drop: товар из таблицы → корзина ==============
        private void Basket_DragEnter(object sender, DragEventArgs e)
        {
            // Разрешаем drop только если тащим наш Product
            if (e.Data.GetDataPresent(typeof(Product)))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void Basket_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Product)))
            {
                var p = e.Data.GetData(typeof(Product)) as Product;
                if (p != null)
                {
                    TryAddToBasket(p); // откроется окно ввода количества
                }
            }
            e.Handled = true;
        }





        // ============== Прямой вызов команды ==============
        private void DirectExport_Click(object sender, RoutedEventArgs e)
            => MyCommands.ExportCommand.Execute(null, this);
    }
}