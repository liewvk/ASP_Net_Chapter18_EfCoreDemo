using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfCoreDemo.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100000000)]
    public int PriceCents { get; set; }

    [Range(0, 1000000)]
    public int Stock { get; set; }

    [NotMapped]
    public decimal Price => PriceCents / 100m;
}

