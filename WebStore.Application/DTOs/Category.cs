using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebStore.Application.Interfaces;

namespace WebStore.Application.DTOs;

public sealed class Category : IDisable
{
    [Key]
    public int Id { get; set; }

    [MaxLength(20)]
    [Column(TypeName = "VARCHAR")]
    public string Name { get; set; } = null!;

    [MaxLength(300)]
    [Column(TypeName = "VARCHAR")]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();

    public ActivityInfo Activity { get; set; } = null!;
}
