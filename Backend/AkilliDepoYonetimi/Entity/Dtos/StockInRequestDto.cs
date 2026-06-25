namespace Entity.Dtos;
public sealed record StockInRequestDto(
       Guid CompanyId,
    Guid ProductId,
    int Quantity
);