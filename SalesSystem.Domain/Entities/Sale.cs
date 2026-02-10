using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSystem.Domain.Entities;

public class Sale
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

    public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
}
