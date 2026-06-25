using Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entity.Configurations;
internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.ProductName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Description)
           .HasMaxLength(100);

        builder.Property(x => x.Price)
    .HasColumnType("decimal(18,2)");
    }
}
