namespace WarehouseApp.Models
{
    /// <summary>Строка заказа: какой товар, сколько, по какой цене на момент оформления.</summary>
    public class OrderItem
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }

        /// <summary>Цена на момент оформления заказа (чтобы не зависеть от будущих изменений).</summary>
        public decimal PriceAtPurchase { get; set; }

        /// <summary>Сумма по строке: цена × количество.</summary>
        public decimal LineTotal => PriceAtPurchase * Quantity;

        /// <summary>Человекочитаемая строка для ListBox в деталях заказа.</summary>
        public override string ToString() => $"{Product.Name} × {Quantity} = {LineTotal:N0} ₽";
    }
}