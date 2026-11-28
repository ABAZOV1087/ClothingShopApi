namespace ClothingShopApi.Models;

public enum OrderStatus
{
    Created,
    InProcessing,
    Completed,
    Cancelled
}

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    public int UserId { get; set; }
    public User? User { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ClothingId { get; set; }
    public Clothing? Clothing { get; set; }
    public int ClothingSizeId { get; set; }
    public ClothingSize? ClothingSize { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}