namespace Entity.Dtos;
public sealed record StockOutRequestDto(
       Guid CompanyId,
    Guid ProductId,
    int Quantity
);