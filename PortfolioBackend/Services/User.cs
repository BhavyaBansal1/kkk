using System.Text.Json;
using PortfolioBackend.Models;

namespace PortfolioBackend.Services;

public class User
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public User(IWebHostEnvironment env)
    {
        _filePath = Path.Combine(env.ContentRootPath, "Data", "users.json");
    }

    public async Task<List<UserModel>> LoadAsync()
    {
        await _lock.WaitAsync();

        try
        {
            if (!File.Exists(_filePath))
            {
                var users = new List<UserModel>();
                await SaveInternalAsync(users);
                return users;
            }

            var json = await File.ReadAllTextAsync(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<UserModel>();

            return JsonSerializer.Deserialize<List<UserModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<UserModel>();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAsync(List<UserModel> users)
    {
        await _lock.WaitAsync();

        try
        {
            await SaveInternalAsync(users);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task SaveInternalAsync(List<UserModel> users)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        var json = JsonSerializer.Serialize(users, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_filePath, json);
    }
}