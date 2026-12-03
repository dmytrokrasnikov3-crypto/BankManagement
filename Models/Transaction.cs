using System;
using System.Text.Json.Serialization;

namespace BankManagementWpf.Models;

/// <summary>
/// Представляє запис про окрему фінансову транзакцію (поповнення, зняття або переказ).
/// </summary>
public class Transaction
{
    /// <summary>
    /// Унікальний ідентифікатор транзакції.
    /// </summary>
    [JsonInclude]
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// Грошова сума операції.
    /// </summary>
    [JsonInclude]
    public Money Amount { get; private set; }

    /// <summary>
    /// Тип фінансової операції.
    /// </summary>
    [JsonInclude]
    public TransactionType Type { get; private set; }

    /// <summary>
    /// Дата та час проведення транзакції.
    /// </summary>
    [JsonInclude]
    public DateTime Timestamp { get; private set; }

    /// <summary>
    /// Текстовий опис або коментар до операції.
    /// </summary>
    [JsonInclude]
    public string Description { get; private set; }

    /// <summary>
    /// Прапорець, що вказує на успішність виконання транзакції.
    /// </summary>
    [JsonInclude]
    public bool IsSuccessful { get; private set; }

    /// <summary>
    /// Отримує відформатований рядок для відображення транзакції у списку інтерфейсу.
    /// </summary>
    [JsonIgnore]
    public string DisplayValue => GetSummary();

    /// <summary>
    /// Отримує HEX-код кольору для візуального виділення транзакції в UI (зелений — поповнення, червоний — списання/помилка).
    /// </summary>
    [JsonIgnore]
    public string DisplayColor
    {
        get
        {
            if (!IsSuccessful) return "#E74C3C";
            return Type == TransactionType.Deposit ? "#27AE60" : "#C0392B";
        }
    }

    /// <summary>
    /// Ініціалізує новий екземпляр класу <see cref="Transaction"/>.
    /// </summary>
    /// <param name="amount">Сума транзакції.</param>
    /// <param name="type">Тип транзакції.</param>
    /// <param name="description">Опис операції.</param>
    /// <param name="isSuccessful">Статус успішності виконання.</param>
    public Transaction(Money amount, TransactionType type, string description, bool isSuccessful = true)
    {
        Amount = amount;
        Type = type;
        Description = description ?? "Без опису";
        Timestamp = DateTime.Now;
        IsSuccessful = isSuccessful;
    }

    /// <summary>
    /// Конструктор для десеріалізації транзакції із формату JSON.
    /// </summary>
    [JsonConstructor]
    public Transaction(Guid id, Money amount, TransactionType type, DateTime timestamp, string description, bool isSuccessful)
    {
        Id = id;
        Amount = amount;
        Type = type;
        Timestamp = timestamp;
        Description = description ?? "Без опису";
        IsSuccessful = isSuccessful;
    }

    /// <summary>
    /// Формує текстове зведення про транзакцію із зазначенням дати, типу, суми, опису та статусу.
    /// </summary>
    /// <returns>Детальний рядок інформації про операцію.</returns>
    public string GetSummary()
    {
        string status = IsSuccessful ? "OK" : "ПОМИЛКА";
        return $"[{Timestamp:dd.MM.yyyy HH:mm}] {Type}: {Amount} | {Description} ({status})";
    }
}