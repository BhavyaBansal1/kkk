namespace PortfolioBackend.Models;

public class TradeRequest
{
    public string StockName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Type { get; set; } = "stock";
}