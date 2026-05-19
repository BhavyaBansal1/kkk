using System.Text.Json;
using PortfolioBackend.Models;

namespace PortfolioBackend.Services;

public class Portfolio
{
    private readonly string _dataFolder;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public Portfolio(IWebHostEnvironment env)
    {
        _dataFolder = Path.Combine(env.ContentRootPath, "Data");
    }

    private string GetFilePath(string email)
    {
        var safeEmail = email
            .Replace("@", "_")
            .Replace(".", "_")
            .Replace(" ", "_");

        return Path.Combine(_dataFolder, $"portfolio_{safeEmail}.json");
    }

    public async Task<PortfolioData> LoadAsync(string email)
    {
        await _lock.WaitAsync();

        try
        {
            var filePath = GetFilePath(email);

            if (!File.Exists(filePath))
            {
                var defaultData = GetDefaultData();
                await SaveInternalAsync(filePath, defaultData);
                return defaultData;
            }

            var json = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                var defaultData = GetDefaultData();
                await SaveInternalAsync(filePath, defaultData);
                return defaultData;
            }

            var data = JsonSerializer.Deserialize<PortfolioData>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? GetDefaultData();

            data.Holdings ??= new List<HoldingModel>();
            data.Transactions ??= new List<TransactionModel>();

            return data;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(string email, PortfolioData data)
    {
        await _lock.WaitAsync();

        try
        {
            var filePath = GetFilePath(email);

            data.Holdings ??= new List<HoldingModel>();
            data.Transactions ??= new List<TransactionModel>();

            await SaveInternalAsync(filePath, data);
        }
        finally
        {
            _lock.Release();
        }
    }

    public PortfolioData GetDefaultData()
    {
        return new PortfolioData
        {
            BalanceAmount = 10000,
            Holdings = new List<HoldingModel>(),
            Transactions = new List<TransactionModel>()
        };
    }

    private async Task SaveInternalAsync(string filePath, PortfolioData data)
    {
        Directory.CreateDirectory(_dataFolder);

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(filePath, json);
    }
}