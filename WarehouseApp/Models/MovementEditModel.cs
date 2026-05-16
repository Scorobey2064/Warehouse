using WarehouseData.Models;

namespace WarehouseApp.Models;

public class MovementEditModel
{
    public InvoiceType Type { get; set; } = InvoiceType.Incoming;
    public int Quantity { get; set; } = 1;
}
