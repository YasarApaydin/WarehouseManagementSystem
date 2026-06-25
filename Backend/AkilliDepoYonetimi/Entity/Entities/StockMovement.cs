using Entity.Common;
using Entity.Enum;

namespace Entity.Entities;
public class StockMovement : BaseEntity
{

    public Guid ProductId { get; set; }

    public Product Product { get; set; }

    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    public int Quantity { get; set; }

    public StockMovementType MovementType { get; set; }
}
