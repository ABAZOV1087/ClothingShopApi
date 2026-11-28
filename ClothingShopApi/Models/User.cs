namespace ClothingShopApi.Models;

public enum UserRole
{
    User,
    Manager
}

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public List<Order> Orders { get; set; } = [];
}