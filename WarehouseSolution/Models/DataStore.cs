using System.Collections.ObjectModel;
using System.Linq;

namespace WarehouseApp.Models
{
    /// <summary>
    /// Единое хранилище данных на всё приложение (синглтон).
    /// Все страницы читают товары и заказы отсюда — данные везде одинаковые.
    /// </summary>
    public sealed class DataStore
    {
        // ===== Синглтон =====
        private static readonly DataStore _instance = new();
        public static DataStore Instance => _instance;
        private DataStore() { SeedDemoData(); }

        // ===== Данные =====
        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Order> Orders { get; } = new();

        // ===== Счётчики Id =====
        private int _nextProductId = 1;
        private int _nextOrderId = 1;

        public int NextProductId() => _nextProductId++;
        public int NextOrderId() => _nextOrderId++;

        // ===== Операции =====

        /// <summary>Создать новый заказ и положить в хранилище.</summary>
        public Order CreateOrder(string customer)
        {
            var order = new Order
            {
                Id = NextOrderId(),
                Customer = customer
            };
            Orders.Add(order);
            return order;
        }

        /// <summary>Удалить заказ из хранилища.</summary>
        public void DeleteOrder(Order order) => Orders.Remove(order);

        /// <summary>Количество товаров на складе (сумма по всем позициям).</summary>
        public int TotalUnitsInStock => Products.Sum(p => p.Quantity);

        /// <summary>Занятых ячеек — считаем «1 позиция товара = 1 ячейка».</summary>
        public int UsedCells => Products.Count;

        /// <summary>Свободных ячеек — из 100 условных.</summary>
        public int FreeCells => 100 - UsedCells;

        // ===== Демо-данные при старте =====
        private void SeedDemoData()
        {
            Products.Add(new Product { Id = NextProductId(), Name = "Клавиатура", Price = 1500m, Quantity = 10 });
            Products.Add(new Product { Id = NextProductId(), Name = "Мышь", Price = 800m, Quantity = 25 });
            Products.Add(new Product { Id = NextProductId(), Name = "Монитор 24\"", Price = 15000m, Quantity = 5 });
            Products.Add(new Product { Id = NextProductId(), Name = "Кабель HDMI", Price = 300m, Quantity = 50 });
            Products.Add(new Product { Id = NextProductId(), Name = "Наушники", Price = 2500m, Quantity = 12 });
        }
    }
}