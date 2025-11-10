using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WebAPITest.Models;

public partial class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public Guid CategoryId { get; set; }

    public DateTime CreatedDate { get; set; }

    public bool IsActive { get; set; }

    [JsonIgnore]
    public virtual Category? Category { get; set; } = null!;
}
