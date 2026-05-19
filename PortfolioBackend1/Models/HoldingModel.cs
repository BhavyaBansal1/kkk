namespace PortfolioBackend.Models;

public class HoldingModel
{
    public string StockName { get; set; } = "";
    public int Quantity { get; set; }
    public long CurrentTime { get; set; }
    public string Type { get; set; } = "stock";
    public decimal Price { get; set; }
    public decimal AvgPrice { get; set; }
}