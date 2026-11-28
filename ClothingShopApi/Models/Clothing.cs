namespace ClothingShopApi.Models;

public class Clothing
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int PurchaseCount { get; set; } = 0;
    public string ClothingType { get; set; } = "Футболка";
    public bool IsAvailable { get; set; } = true;
    public List<ClothingSize> Sizes { get; set; } = [];
}

public class ClothingSize
{
    public int Id { get; set; }
    public string LetterSize { get; set; } = string.Empty;
    public int NumericSize { get; set; }
    public int AvailableQuantity { get; set; }
    public int ClothingId { get; set; }
    public Clothing? Clothing { get; set; }
}