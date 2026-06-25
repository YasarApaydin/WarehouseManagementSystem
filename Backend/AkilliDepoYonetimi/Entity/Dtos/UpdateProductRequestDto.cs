namespace Entity.Dtos;
public sealed record UpdateProductRequestDto(
    Guid Id,
    Guid CompanyId,
    string ProductName,
    string Barcode,
    string Description,
    decimal? Price
 
);