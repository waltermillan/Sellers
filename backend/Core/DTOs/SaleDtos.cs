using System.ComponentModel.DataAnnotations;

namespace Core.DTOs;

public class SaleResponse
{
    public int Id { get; set; }
    public int IdBuyer { get; set; }
    public int IdSeller { get; set; }
    public int IdProduct { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public int Quantity { get; set; }
}

// Amount is not accepted from the client: the server calculates it (price x quantity)
public class SaleRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? IdBuyer { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? IdSeller { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? IdProduct { get; set; }

    [Required]
    public DateTime? Date { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? Quantity { get; set; }
}
