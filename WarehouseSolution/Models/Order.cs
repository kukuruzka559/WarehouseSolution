using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace WarehouseApp.Models
{
    /// <summary>Заказ клиента.</summary>
    public class Order : INotifyPropertyChanged
    {
        private OrderStatus _status;

        public int Id { get; set; }
        public string Customer { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>Состав заказа.</summary>
        public ObservableCollection<OrderItem> Items { get; } = new();

        /// <summary>Статус. При изменении обновляет UI и пересчитывает статистику.</summary>
        public OrderStatus Status
        {
            get => _status;
            set
            {
                if (_status == value) return;
                _status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
            }
        }

        /// <summary>Человекочитаемый статус для отображения.</summary>
        public string StatusText => Status.ToRussian();

        /// <summary>Итоговая сумма заказа — считается по строкам.</summary>
        public decimal TotalPrice => Items.Sum(i => i.LineTotal);

        /// <summary>Короткое описание для отображения в списках.</summary>
        public string ShortInfo => $"№{Id} — {Customer} ({Items.Count} поз., {TotalPrice:N0} Р.)";

        public override string ToString() => $"№{Id} — {Customer} — {TotalPrice:N0} Р. [{StatusText}]";

        /// <summary>Добавить товар в заказ и сразу пересчитать сумму.</summary>
        public void AddItem(Product p, int qty)
        {
            Items.Add(new OrderItem
            {
                Product = p,
                Quantity = qty,
                PriceAtPurchase = p.Price
            });
            OnPropertyChanged(nameof(TotalPrice));
            OnPropertyChanged(nameof(ShortInfo));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}