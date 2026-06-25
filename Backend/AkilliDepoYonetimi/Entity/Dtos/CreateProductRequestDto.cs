namespace Entity.Dtos;
public sealed record CreateProductRequestDto(
    Guid CompanyId,
    string ProductName,
    string Barcode,
    string Description,
    decimal Price,
    Guid CategoryId,
    int StockQuantity
);