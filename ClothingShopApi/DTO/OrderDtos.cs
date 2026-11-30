namespace ClothingShopApi.DTO;

public record CreateOrderItemDto(
    int ClothingId,
    int SizeId,
    int Quantity
);

public record CreateOrderRequestDto(
    List<CreateOrderItemDto> Items
);

public record OrderItemResponseDto(
    int ClothingId,
    string ClothingName,
    string LetterSize,
    int Quantity,
    decimal UnitPrice
);

public record OrderResponseDto(
    int Id,
    DateTime CreatedAt,
    string Status,
    int UserId,
    string UserLogin,
    List<OrderItemResponseDto> Items,
    decimal TotalPrice
);
