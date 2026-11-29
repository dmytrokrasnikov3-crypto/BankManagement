using System;

namespace BankManagementWpf.Models;

// Ощадний рахунок (нащадок базового класу Account)
public class SavingsAccount : Account
{
    public decimal InterestRate { get; private set; }
    public DateTime LastInterestApplied { get; private set; }
    public decimal MinimumBalance { get; private set; }
    public int AutoCapitalizationDays { get; private set; } = 30;
    public bool IsLocked { get; private set; }

    public SavingsAccount(string accountNumber, string ownerName, decimal initialBalance, decimal interestRate, decimal minimumBalance = 100m)
        : base(accountNumber, ownerName, initialBalance)
    {
        InterestRate = interestRate > 0 ? interestRate : 1.0m;
        MinimumBalance = minimumBalance;
        LastInterestApplied = DateTime.Now;
        IsLocked = false;
    }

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
            
            // Виклик події для UI
            RaiseNotification($"[УСПІХ] Знято {amount} UAH з {AccountNumber}. Залишок: {Balance} UAH.");
            return true;
        }
        catch (Exception ex)
        {
            Transactions.Add(new Transaction(new Money(0), TransactionType.Withdrawal, $"Невдале зняття: {ex.Message}", false));
            
            // Виклик події при помилці
            RaiseNotification($"[ПОМИЛКА ЗНЯТТЯ] {ex.Message}");
            return false;
        }
    }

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