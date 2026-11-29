using System;
using System.Collections.Generic;
using System.Linq;
using BankManagementWpf.Models;

namespace BankManagementWpf.Services;

public class Bank
{
    // Події банку (Events)
    public event EventHandler<Account>? AccountOpened;
    public event EventHandler<string>? FundsTransferred;

    public string BankName { get; }
    public string SwiftCode { get; }
    public List<Account> Accounts { get; } = new List<Account>();

    public int TotalAccountsCount => Accounts.Count;
    public decimal TotalBankCapital => Accounts.Sum(a => a.Balance);
    public bool IsOperational { get; private set; } = true;

    public Account? this[string accountNumber] => FindAccount(accountNumber);

    public Bank(string bankName, string swiftCode)
    {
        BankName = bankName ?? "Головний Банк";
        SwiftCode = swiftCode ?? "BANKUA2X";
    }

    // Використання узагальненого результату OperationResult<Account>
    public OperationResult<Account> OpenAccount(Account account)
    {
        try
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account), "Рахунок не може бути null.");

            if (Accounts.Any(a => a.AccountNumber == account.AccountNumber))
                throw new InvalidOperationException($"Рахунок з номером {account.AccountNumber} вже існує.");

            Accounts.Add(account);
            
            // Генерація події відкриття рахунку
            AccountOpened?.Invoke(this, account);

            return OperationResult<Account>.Success($"Рахунок {account.AccountNumber} успішно відкрито.", account);
        }
        catch (Exception ex)
        {
            return OperationResult<Account>.Failure(ex.Message);
        }
    }

    // Узагальнений метод (Generic Method) для отримання рахунків конкретного типу
    public List<T> GetAccountsOfType<T>() where T : Account
    {
        return Accounts.OfType<T>().ToList();
    }

    public List<Account> GetAccountsByCondition(Func<Account, bool> predicate)
    {
        return Accounts.Where(predicate).ToList();
    }

    public OperationResult<decimal> TransferFunds(string sourceAccNum, string targetAccNum, decimal amount)
    {
        try
        {
            if (sourceAccNum == targetAccNum)
                throw new InvalidOperationException("Неможливо переказати кошти на той самий рахунок.");

            var source = this[sourceAccNum] ?? throw new KeyNotFoundException($"Рахунок-відправник {sourceAccNum} не знайдено.");
            var target = this[targetAccNum] ?? throw new KeyNotFoundException($"Рахунок-отримувач {targetAccNum} не знайдено.");

            if (source.Withdraw(amount, $"Переказ на рахунок {targetAccNum}"))
            {
                target.Deposit(amount, $"Переказ від рахунку {sourceAccNum}");
                
                string info = $"Переказ {amount:F2} UAH з {sourceAccNum} на {targetAccNum} виконано успішно.";
                FundsTransferred?.Invoke(this, info);
                return OperationResult<decimal>.Success(info, amount);
            }

            return OperationResult<decimal>.Failure("Не вдалося списати кошти з рахунку-відправника.");
        }
        catch (Exception ex)
        {
            return OperationResult<decimal>.Failure(ex.Message);
        }
    }

    public Account? FindAccount(string accountNumber) =>
        Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
}