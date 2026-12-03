using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BankManagementWpf.Models;

/// <summary>
/// Ощадний банківський рахунок із нарахуванням відсотків та контролем незнижуваного мінімального залишку.
/// </summary>
public class SavingsAccount : Account
{
    /// <summary>
    /// Річна або періодична відсоткова ставка за депозитом.
    /// </summary>
    [JsonInclude]
    public decimal InterestRate { get; private set; }

    /// <summary>
    /// Дата останнього нарахування відсотків.
    /// </summary>
    [JsonInclude]
    public DateTime LastInterestApplied { get; private set; }

    /// <summary>
    /// Мінімальний незнижуваний залишок коштів, який має залишатися на рахунку після зняття.
    /// </summary>
    [JsonInclude]
    public decimal MinimumBalance { get; private set; }

    /// <summary>
    /// Періодичність автокапіталізації відсотків у днях.
    /// </summary>
    [JsonInclude]
    public int AutoCapitalizationDays { get; private set; } = 30;

    /// <summary>
    /// Вказує, чи заблоковано операції зняття коштів із рахунку.
    /// </summary>
    [JsonInclude]
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Ініціалізує новий екземпляр ощадного рахунку <see cref="SavingsAccount"/>.
    /// </summary>
    /// <param name="accountNumber">Унікальний номер рахунку.</param>
    /// <param name="ownerName">ПІБ власника рахунку.</param>
    /// <param name="initialBalance">Початковий баланс.</param>
    /// <param name="interestRate">Відсоткова ставка.</param>
    /// <param name="minimumBalance">Мінімальний обов'язковий залишок (за замовчуванням 100 UAH).</param>
    public SavingsAccount(string accountNumber, string ownerName, decimal initialBalance, decimal interestRate, decimal minimumBalance = 100m)
        : base(accountNumber, ownerName, initialBalance)
    {
        InterestRate = interestRate > 0 ? interestRate : 1.0m;
        MinimumBalance = minimumBalance;
        LastInterestApplied = DateTime.Now;
        IsLocked = false;
    }

    /// <summary>
    /// Конструктор для повного відновлення об'єкта <see cref="SavingsAccount"/> при десеріалізації з JSON.
    /// </summary>
    [JsonConstructor]
    public SavingsAccount(
        Guid id,
        string accountNumber,
        string ownerName,
        decimal balance,
        List<Transaction>? transactions,
        DateTime createdAt,
        bool isActive,
        decimal interestRate,
        DateTime lastInterestApplied,
        decimal minimumBalance,
        int autoCapitalizationDays,
        bool isLocked)
        : base(accountNumber, ownerName, balance)
    {
        Id = id;
        Transactions = transactions ?? new List<Transaction>();
        CreatedAt = createdAt;
        IsActive = isActive;
        InterestRate = interestRate;
        LastInterestApplied = lastInterestApplied;
        MinimumBalance = minimumBalance;
        AutoCapitalizationDays = autoCapitalizationDays;
        IsLocked = isLocked;
    }

    /// <summary>
    /// Знімає кошти з ощадного рахунку з перевіркою блокування та дотримання мінімального залишку.
    /// </summary>
    /// <param name="amount">Сума для зняття.</param>
    /// <param name="description">Опис операції зняття.</param>
    /// <returns><c>true</c>, якщо списання виконано успішно; інакше — <c>false</c>.</returns>
    public override bool Withdraw(decimal amount, string description = "Зняття з ощадного рахунку")
    {
        try
        {
            if (IsLocked)
                throw new InvalidOperationException("Рахунок заблоковано для зняття.");

            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сума зняття повинна бути більшою за нуль.");

            if (Balance - amount < MinimumBalance)
                throw new InvalidOperationException($"Неможливо зняти кошти. Необхідний мінімальний залишок: {MinimumBalance} UAH.");

            Balance -= amount;
            var money = new Money(amount);

            Transactions.Add(new Transaction(money, TransactionType.Withdrawal, description, true));
            RaiseNotification($"[УСПІХ] Знято {amount} UAH з {AccountNumber}. Залишок: {Balance} UAH.");
            return true;
        }
        catch (Exception ex)
        {
            Transactions.Add(new Transaction(new Money(0), TransactionType.Withdrawal, $"Невдале зняття: {ex.Message}", false));
            RaiseNotification($"[ПОМИЛКА ЗНЯТТЯ] {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Розраховує та зараховує відсотки на поточний залишок рахунку.
    /// </summary>
    public void ApplyInterest()
    {
        try
        {
            decimal interest = Balance * (InterestRate / 100m);
            Deposit(interest, $"Нарахування відсотків ({InterestRate}%)");
            LastInterestApplied = DateTime.Now;
        }
        catch (Exception ex)
        {
            RaiseNotification($"[ПОМИЛКА ВІДСОТКІВ] {ex.Message}");
        }
    }
}