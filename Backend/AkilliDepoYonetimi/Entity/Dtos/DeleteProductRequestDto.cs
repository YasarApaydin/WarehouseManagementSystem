namespace Entity.Dtos;
public sealed record DeleteProductRequestDto(
    Guid Id,
    Guid CompanyId
);