using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBackend.Models;
using PortfolioBackend.Services;

namespace PortfolioBackend.Controllers;

[ApiController]
[Route("api/trade")]
[Authorize]
public class TradeController : ControllerBase
{
    private readonly Portfolio _store;

    public TradeController(Portfolio store)
    {
        _store = store;
    }

    private string? GetUserEmail()
    {
        return User.FindFirstValue(ClaimTypes.Email);
    }

    [HttpPost("buy")]
    public async Task<IActionResult> Buy(TradeRequest request)
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        if (string.IsNullOrWhiteSpace(request.StockName))
            return BadRequest("Enter stock name");

        if (request.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero");

        if (request.Price <= 0)
            return BadRequest("Price must be greater than zero");

        var data = await _store.LoadAsync(email);

        var cost = request.Quantity * request.Price;

        if (cost > data.BalanceAmount)
            return BadRequest("Not enough balance");

        data.BalanceAmount -= cost;

        var existing = data.Holdings.FirstOrDefault(h =>
            h.StockName.Equals(request.StockName, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            var oldValue = existing.Quantity * existing.AvgPrice;
            var newValue = request.Quantity * request.Price;

            existing.Quantity += request.Quantity;
            existing.Price = request.Price;
            existing.Type = request.Type;
            existing.CurrentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            existing.AvgPrice = Math.Round((oldValue + newValue) / existing.Quantity, 2);
        }
        else
        {
            data.Holdings.Add(new HoldingModel
            {
                StockName = request.StockName,
                Quantity = request.Quantity,
                Price = request.Price,
                AvgPrice = request.Price,
                Type = request.Type,
                CurrentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            });
        }

        data.Transactions.Add(new TransactionModel
        {
            StockName = request.StockName,
            Quantity = request.Quantity,
            Price = request.Price,
            Type = "Buy",
            CurrentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        });

        await _store.SaveAsync(email, data);

        return Ok(data);
    }

    [HttpPost("sell")]
    public async Task<IActionResult> Sell(TradeRequest request)
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        if (string.IsNullOrWhiteSpace(request.StockName))
            return BadRequest("Enter stock name");

        if (request.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero");

        if (request.Price <= 0)
            return BadRequest("Price must be greater than zero");

        var data = await _store.LoadAsync(email);

        var existing = data.Holdings.FirstOrDefault(h =>
            h.StockName.Equals(request.StockName, StringComparison.OrdinalIgnoreCase));

        if (existing == null || existing.Quantity < request.Quantity)
            return BadRequest("Not enough shares");

        existing.Quantity -= request.Quantity;
        existing.Price = request.Price;
        existing.CurrentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        if (existing.Quantity == 0)
        {
            data.Holdings.Remove(existing);
        }

        var amount = request.Quantity * request.Price;
        data.BalanceAmount += amount;

        data.Transactions.Add(new TransactionModel
        {
            StockName = request.StockName,
            Quantity = request.Quantity,
            Price = request.Price,
            Type = "Sell",
            CurrentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        });

        await _store.SaveAsync(email, data);

        return Ok(data);
    }
}