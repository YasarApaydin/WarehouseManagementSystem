using Entity.Dtos;
using Entity.Entities;

namespace Entity.Mappings;
public static class ProductMapping
{
    public static void ApplyUpdate(this Product product, UpdateProductRequestDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.ProductName))
            product.ProductName = dto.ProductName;

        if (!string.IsNullOrWhiteSpace(dto.Barcode))
            product.Barcode = dto.Barcode;

        if (!string.IsNullOrWhiteSpace(dto.Description))
            product.Description = dto.Description;

        if (dto.Price.HasValue)
            product.Price = dto.Price.Value;

      
    }
}