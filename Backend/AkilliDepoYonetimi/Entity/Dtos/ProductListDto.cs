namespace Entity.Dtos;
public sealed record ProductListDto(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string ProductName,
    string Barcode,
    decimal Price,
    int StockQuantity,
    string Description
);