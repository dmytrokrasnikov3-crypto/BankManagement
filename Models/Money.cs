using System;
using System.Text.Json.Serialization;

namespace BankManagementWpf.Models;

/// <summary>
/// Незмінна структура (значимий тип) для безпечного представлення грошової суми та валюти з підтримкою арифметичних операторів.
/// </summary>
public struct Money
{
    /// <summary>
    /// Отримує числове значення грошової суми.
    /// </summary>
    [JsonInclude]
    public decimal Amount { get; private set; }

    /// <summary>
    /// Отримує міжнародний код валюти (за замовчуванням UAH).
    /// </summary>
    [JsonInclude]
    public string Currency { get; private set; }

    /// <summary>
    /// Отримує дату та час створення екземпляра грошової суми.
    /// </summary>
    [JsonInclude]
    public DateTime FormattedDate { get; private set; }

    /// <summary>
    /// Показує, чи дорівнює грошова сума нулю.
    /// </summary>
    [JsonIgnore]
    public bool IsZero => Amount == 0;

    /// <summary>
    /// Повертає відформатований рядок суми разом із валютою (наприклад, "100.00 UAH").
    /// </summary>
    [JsonIgnore]
    public string DisplayValue => $"{Amount:F2} {Currency}";

    /// <summary>
    /// Ініціалізує новий екземпляр структури <see cref="Money"/>.
    /// </summary>
    /// <param name="amount">Сума грошей (не може бути від'ємною).</param>
    /// <param name="currency">Код валюти (за замовчуванням "UAH").</param>
    /// <exception cref="ArgumentException">Виникає, якщо передано від'ємну суму.</exception>
    public Money(decimal amount, string currency = "UAH")
    {
        if (amount < 0)
            throw new ArgumentException("Сума грошей не може бути від'ємною.", nameof(amount));

        Amount = amount;
        Currency = string.IsNullOrWhiteSpace(currency) ? "UAH" : currency;
        FormattedDate = DateTime.Now;
    }

    /// <summary>
    /// Конструктор для десеріалізації структури <see cref="Money"/> із формату JSON.
    /// </summary>
    [JsonConstructor]
    public Money(decimal amount, string currency, DateTime formattedDate)
    {
        Amount = amount;
        Currency = string.IsNullOrWhiteSpace(currency) ? "UAH" : currency;
        FormattedDate = formattedDate;
    }

    /// <summary>
    /// Додає дві грошові суми.
    /// </summary>
    public static Money operator +(Money left, Money right) => new Money(left.Amount + right.Amount, left.Currency);

    /// <summary>
    /// Віднімає одну грошову суму від іншої.
    /// </summary>
    public static Money operator -(Money left, Money right) => new Money(left.Amount - right.Amount, left.Currency);

    /// <summary>
    /// Перевіряє, чи є перша сума більшою за другу.
    /// </summary>
    public static bool operator >(Money left, Money right) => left.Amount > right.Amount;

    /// <summary>
    /// Перевіряє, чи є перша сума меншою за другу.
    /// </summary>
    public static bool operator <(Money left, Money right) => left.Amount < right.Amount;

    /// <summary>
    /// Повертає рядкове представлення грошової суми.
    /// </summary>
    /// <returns>Відформатований рядок зі значенням та валютою.</returns>
    public override string ToString() => DisplayValue;
}