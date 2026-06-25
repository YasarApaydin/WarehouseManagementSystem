namespace Entity.Dtos;
public sealed record ProductDto(
   Guid Id,
    string ProductName,
    string Barcode,
    string Description,
    decimal Price,
    int StockQuantity,
     string CategoryName
);