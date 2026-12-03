using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BankManagementWpf.Models;

/// <summary>
/// Базовий абстрактний клас банківського рахунку, що реалізує інтерфейс <see cref="ITransactionable"/>.
/// </summary>
public abstract class Account : ITransactionable
{
    /// <summary>
    /// Подія, що сповіщає підписників про виконання операцій або виникнення помилок за рахунком.
    /// </summary>
    public event EventHandler<string>? NotificationOccurred;

    /// <summary>
    /// Унікальний системний ідентифікатор рахунку.
    /// </summary>
    [JsonInclude]
    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>
    /// Унікальний номер банківського рахунку (наприклад, у форматі UA...).
    /// </summary>
    [JsonInclude]
    public string AccountNumber { get; protected set; }

    /// <summary>
    /// ПІБ власника рахунку.
    /// </summary>
    [JsonInclude]
    public string OwnerName { get; protected set; }

    /// <summary>
    /// Поточний грошовий баланс рахунку.
    /// </summary>
    [JsonInclude]
    public decimal Balance { get; protected set; }

    /// <summary>
    /// Внутрішній список усіх фінансових транзакцій за рахунком.
    /// </summary>
    [JsonInclude]
    public List<Transaction> Transactions { get; protected set; } = new List<Transaction>();

    /// <summary>
    /// Дата та час відкриття рахунку.
    /// </summary>
    [JsonInclude]
    public DateTime CreatedAt { get; protected set; } = DateTime.Now;

    /// <summary>
    /// Показує, чи є рахунок активним для проведення операцій.
    /// </summary>
    [JsonInclude]
    public bool IsActive { get; protected set; } = true;

    /// <summary>
    /// Ініціалізує базові параметри банківського рахунку.
    /// </summary>
    /// <param name="accountNumber">Номер рахунку.</param>
    /// <param name="ownerName">ПІБ власника.</param>
    /// <param name="initialBalance">Початковий баланс (має бути невід'ємним).</param>
    /// <exception cref="ArgumentException">Виникає при порожньому номері/імені або від'ємному стартовому балансі.</exception>
    protected Account(string accountNumber, string ownerName, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Номер рахунку не може бути порожнім.", nameof(accountNumber));

        if (string.IsNullOrWhiteSpace(ownerName))
            throw new ArgumentException("Ім'я власника не може бути порожнім.", nameof(ownerName));

        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = initialBalance >= 0 ? initialBalance : throw new ArgumentException("Початковий баланс не може бути від'ємним.", nameof(initialBalance));
    }

    /// <summary>
    /// Захищений конструктор без параметрів для підтримки десеріалізації.
    /// </summary>
    protected Account()
    {
        AccountNumber = string.Empty;
        OwnerName = string.Empty;
    }

    /// <summary>
    /// Викликає подію <see cref="NotificationOccurred"/> для інформування підписників.
    /// </summary>
    /// <param name="message">Текст сповіщення.</param>
    protected void RaiseNotification(string message)
    {
        NotificationOccurred?.Invoke(this, message);
    }

    /// <summary>
    /// Поповнює баланс рахунку на задану суму та фіксує транзакцію в історії.
    /// </summary>
    /// <param name="amount">Сума поповнення.</param>
    /// <param name="description">Опис операції поповнення.</param>
    /// <returns><c>true</c>, якщо кошти успішно зараховано; інакше — <c>false</c>.</returns>
    public virtual bool Deposit(decimal amount, string description = "Поповнення рахунку")
    {
        try
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сума поповнення повинна бути більшою за нуль.");

            Balance += amount;
            var money = new Money(amount);
            Transactions.Add(new Transaction(money, TransactionType.Deposit, description, true));

            RaiseNotification($"[УСПІХ] Рахунок {AccountNumber} поповнено на {amount} UAH.");
            return true;
        }
        catch (Exception ex)
        {
            Transactions.Add(new Transaction(new Money(0), TransactionType.Deposit, $"Невдале поповнення: {ex.Message}", false));
            RaiseNotification($"[ПОМИЛКА] {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Абстрактний метод списання коштів із рахунку, який має бути реалізований у похідних класах.
    /// </summary>
    /// <param name="amount">Сума для зняття.</param>
    /// <param name="description">Опис операції.</param>
    /// <returns><c>true</c>, якщо зняття успішне; інакше — <c>false</c>.</returns>
    public abstract bool Withdraw(decimal amount, string description = "Зняття коштів");

    /// <summary>
    /// Повертає історію транзакцій рахунку у вигляді колекції лише для читання.
    /// </summary>
    /// <returns>Колекція транзакцій <see cref="IReadOnlyList{Transaction}"/>.</returns>
    public IReadOnlyList<Transaction> GetTransactionHistory() => Transactions.AsReadOnly();
}