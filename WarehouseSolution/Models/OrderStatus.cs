namespace WarehouseApp.Models
{
    /// <summary>Статус заказа на всём жизненном цикле.</summary>
    public enum OrderStatus
    {
        Pending,     // Ожидает обработки
        InProgress,  // В работе / собирается
        Delivered,   // Доставлен
        Cancelled    // Отменён
    }

    /// <summary>Утилиты для работы со статусами — человекочитаемые названия.</summary>
    public static class OrderStatusHelper
    {
        public static string ToRussian(this OrderStatus s) => s switch
        {
            OrderStatus.Pending => "Ожидает",
            OrderStatus.InProgress => "В работе",
            OrderStatus.Delivered => "Доставлен",
            OrderStatus.Cancelled => "Отменён",
            _ => s.ToString()
        };

        public static OrderStatus[] All => new[]
        {
            OrderStatus.Pending,
            OrderStatus.InProgress,
            OrderStatus.Delivered,
            OrderStatus.Cancelled
        };
    }
}