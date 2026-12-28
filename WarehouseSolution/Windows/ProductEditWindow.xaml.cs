using System.Windows;
using WarehouseApp.Models;

namespace WarehouseApp.Windows
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product? _existing;

        /// <summary>Результат — готовый объект Product (созданный или изменённый).</summary>
        public Product? Result { get; private set; }

        /// <summary>Создание нового товара.</summary>
        public ProductEditWindow()
        {
            InitializeComponent();
            Title = "Новый товар";
        }

        /// <summary>Редактирование существующего.</summary>
        public ProductEditWindow(Product p) : this()
        {
            _existing = p;
            Title = "Редактирование товара";
            txtName.Text = p.Name;
            txtPrice.Text = p.Price.ToString();
            txtQty.Text = p.Quantity.ToString();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование.");
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть положительным числом.");
                return;
            }
            if (!int.TryParse(txtQty.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Количество должно быть целым неотрицательным.");
                return;
            }

            if (_existing != null)
            {
                // Режим редактирования — изменяем существующий объект
                _existing.Name = txtName.Text.Trim();
                _existing.Price = price;
                _existing.Quantity = qty;
                Result = _existing;
            }
            else
            {
                // Режим создания — новый объект без Id (его выдаст ProductsPage)
                Result = new Product
                {
                    Name = txtName.Text.Trim(),
                    Price = price,
                    Quantity = qty
                };
            }
            DialogResult = true;
        }
    }
}