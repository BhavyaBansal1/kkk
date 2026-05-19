namespace PortfolioBackend.Models;

public class PortfolioData
{
    public decimal BalanceAmount { get; set; }
    public List<HoldingModel> Holdings { get; set; } = new();
    public List<TransactionModel> Transactions { get; set; } = new();
}