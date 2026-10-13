using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WarehouseApp.Models
{
    /// <summary>Товар на складе.</summary>
    public class Product : INotifyPropertyChanged
    {
        private int _quantity;

        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }

        /// <summary>Количество на складе. Меняется при создании заказа.</summary>
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity == value) return;
                _quantity = value;
                OnPropertyChanged();
            }
        }

        /// <summary>Для отображения в таблице: «Клавиатура — 1500 ₽ (10 шт.)».</summary>
        public string Display => $"{Name} — {Price:N0} ₽ ({Quantity} шт.)";

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}