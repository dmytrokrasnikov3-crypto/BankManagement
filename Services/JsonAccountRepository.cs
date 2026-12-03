using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using BankManagementWpf.Models;

namespace BankManagementWpf.Services;

/// <summary>
/// Реалізація узагальненого репозиторію для асинхронної серіалізації та десеріалізації рахунків у файл формату JSON.
/// </summary>
public class JsonAccountRepository : IRepository<Account>
{
    private readonly string _filePath;

    /// <summary>
    /// Ініціалізує новий екземпляр JSON-репозиторію із заданим шляхом до файлу.
    /// </summary>
    /// <param name="filePath">Шлях до JSON-файлу (за замовчуванням "accounts_data.json").</param>
    public JsonAccountRepository(string filePath = "accounts_data.json")
    {
        _filePath = filePath;
    }

    /// <summary>
    /// Асинхронно зчитує та десеріалізує список рахунків із JSON-файлу.
    /// </summary>
    /// <returns>Список завантажених рахунків або порожній список, якщо файл ще не створено.</returns>
    public async Task<List<Account>> LoadAllAsync()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new List<Account>();

            using FileStream stream = File.OpenRead(_filePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var accounts = await JsonSerializer.DeserializeAsync<List<SavingsAccount>>(stream, options);
            return accounts != null ? new List<Account>(accounts) : new List<Account>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ПОМИЛКА АСИНХРОННОГО ЗЧИТАННЯ JSON] {ex.Message}");
            return new List<Account>();
        }
    }

    /// <summary>
    /// Асинхронно серіалізує колекцію рахунків у форматований JSON та записує у файл.
    /// </summary>
    /// <param name="items">Колекція банківських рахунків для збереження.</param>
    /// <returns><c>true</c>, якщо файл успішно перезаписано; інакше — <c>false</c>.</returns>
    public async Task<bool> SaveAllAsync(IEnumerable<Account> items)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            using FileStream stream = File.Create(_filePath);

            var savingsList = items.OfType<SavingsAccount>().ToList();
            await JsonSerializer.SerializeAsync(stream, savingsList, options);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ПОМИЛКА АСИНХРОННОГО ЗБЕРЕЖЕННЯ JSON] {ex.Message}");
            return false;
        }
    }
}