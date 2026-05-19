using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioBackend.Services;

namespace PortfolioBackend.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class PortfolioController : ControllerBase
{
    private readonly Portfolio _store;

    public PortfolioController(Portfolio store)
    {
        _store = store;
    }

    private string? GetUserEmail()
    {
        return User.FindFirstValue(ClaimTypes.Email);
    }

    [HttpGet("holdings")]
    public async Task<IActionResult> GetHoldings()
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        var data = await _store.LoadAsync(email);

        return Ok(data.Holdings);
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        var data = await _store.LoadAsync(email);

        return Ok(data.BalanceAmount);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        var data = await _store.LoadAsync(email);

        var transactions = data.Transactions
            .OrderByDescending(t => t.CurrentTime)
            .Take(5);

        return Ok(transactions);
    }

    [HttpPost("portfolio/reset")]
    public async Task<IActionResult> ResetPortfolio()
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        var data = _store.GetDefaultData();

        await _store.SaveAsync(email, data);

        return Ok(data);
    }

    [HttpPost("holdings/update-prices")]
    public async Task<IActionResult> UpdatePrices()
    {
        var email = GetUserEmail();

        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized("User email not found");

        var data = await _store.LoadAsync(email);

        var random = new Random();

        foreach (var stock in data.Holdings)
        {
            var change = (decimal)(random.NextDouble() * 10 - 5);

            stock.Price = Math.Max(1, Math.Round(stock.Price + change));
            stock.CurrentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        await _store.SaveAsync(email, data);

        return Ok(data.Holdings);
    }
}