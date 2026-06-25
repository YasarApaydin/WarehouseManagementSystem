using Entity.Common;

namespace Entity.Entities;
public class Product : BaseEntity
{



    public Guid CompanyId { get; set; }
    public Company Company { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; }


    public string ProductName { get; set; } = string.Empty;

    public string Barcode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

}
