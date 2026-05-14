using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebStore.Application.DTOs;

public sealed class Order
{
    [Key]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    [Column(TypeName = "MONEY")]
    public decimal TotalPrice { get; set; }

    public DateTime OrderProcessedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(30)]
    [Column(TypeName = "VARCHAR")]
    public string Status { get; set; } = "Created";

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
