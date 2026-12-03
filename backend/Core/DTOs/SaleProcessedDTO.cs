namespace Core.DTOs;

public class SaleProcessedDTO
{
    public int Id { get; set; }
    public int IdSeller { get; set; }
    public string SellerName { get; set; }
    public int IdBuyer { get; set; }
    public string BuyerName { get; set; }
    public int IdProduct { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}
