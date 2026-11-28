namespace ClothingShopApi.DTO;

public record RegisterRequestDto(
    string Login,
    string Password,
    string PhoneNumber,
    string DeliveryAddress
);

public record LoginRequestDto(
    string Login,
    string Password
);

public record AuthResponseDto(
    string Token,
    string Login,
    string Role
);

public record SizeResponseDto(
    int Id,
    string LetterSize,
    int NumericSize,
    int AvailableQuantity
);

public record ClothingResponseDto(
    int Id,
    string Name,
    decimal Price,
    string Description,
    int PurchaseCount,
    string ClothingType,
    bool IsAvailable,
    List<SizeResponseDto> Sizes
);