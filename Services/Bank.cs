using System;
using System.Collections.Generic;
using System.Linq;
using BankManagementWpf.Models;

namespace BankManagementWpf.Services;

/// <summary>
/// Сервісний клас управління банком, який інкапсулює колекцію рахунів, LINQ-пошук, міжбанківські перекази та події.
/// </summary>
public class Bank
{
    /// <summary>
    /// Подія, що виникає після успішного відкриття нового рахунку в банку.
    /// </summary>
    public event EventHandler<Account>? AccountOpened;

    /// <summary>
    /// Подія, що виникає після успішного закриття (видалення) рахунку в банку.
    /// </summary>
    public event EventHandler<string>? AccountClosed;

    /// <summary>
    /// Подія, що виникає після успішного переказу коштів між двома рахунками.
    /// </summary>
    public event EventHandler<string>? FundsTransferred;

    /// <summary>
    /// Назва банківської установи.
    /// </summary>
    public string BankName { get; }

    /// <summary>
    /// Міжнародний SWIFT-код банку.
    /// </summary>
    public string SwiftCode { get; }

    /// <summary>
    /// Колекція всіх відкритих у банку рахунків.
    /// </summary>
    public List<Account> Accounts { get; } = new List<Account>();

    /// <summary>
    /// Загальна кількість активних рахунків у банку.
    /// </summary>
    public int TotalAccountsCount => Accounts.Count;

    /// <summary>
    /// Сумарний капітал банку, обчислений за допомогою LINQ на основі балансів усіх рахунків.
    /// </summary>
    public decimal TotalBankCapital => Accounts.Sum(a => a.Balance);

    /// <summary>
    /// Вказує, чи працює банк у штатному режимі.
    /// </summary>
    public bool IsOperational { get; private set; } = true;

    /// <summary>
    /// Індексатор для швидкого отримання рахунку за його номером.
    /// </summary>
    /// <param name="accountNumber">Номер банківського рахунку.</param>
    /// <returns>Знайдений екземпляр <see cref="Account"/> або <c>null</c>.</returns>
    public Account? this[string accountNumber] => FindAccount(accountNumber);

    /// <summary>
    /// Ініціалізує новий екземпляр банку із заданою назвою та SWIFT-кодом.
    /// </summary>
    /// <param name="bankName">Назва банку.</param>
    /// <param name="swiftCode">SWIFT-код.</param>
    public Bank(string bankName, string swiftCode)
    {
        BankName = bankName ?? "Головний Банк";
        SwiftCode = swiftCode ?? "BANKUA2X";
    }

    /// <summary>
    /// Реєструє новий рахунок у банку з перевіркою унікальності номера через LINQ.
    /// </summary>
    /// <param name="account">Екземпляр рахунку для відкриття.</param>
    /// <returns>Узагальнений результат операції <see cref="OperationResult{Account}"/>.</returns>
    public OperationResult<Account> OpenAccount(Account account)
    {
        try
        {
            if (account == null)
                throw new ArgumentNullException(nameof(account), "Рахунок не може бути null.");

            if (Accounts.Any(a => a.AccountNumber == account.AccountNumber))
                throw new InvalidOperationException($"Рахунок з номером {account.AccountNumber} вже існує.");

            Accounts.Add(account);
            AccountOpened?.Invoke(this, account);

            return OperationResult<Account>.Success($"Рахунок {account.AccountNumber} успішно відкрито.", account);
        }
        catch (Exception ex)
        {
            return OperationResult<Account>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Закриває та видаляє рахунок із банку за умови нульового залишку на балансі.
    /// </summary>
    /// <param name="accountNumber">Номер рахунку для видалення.</param>
    /// <returns>Узагальнений результат операції <see cref="OperationResult{Boolean}"/>.</returns>
    public OperationResult<bool> CloseAccount(string accountNumber)
    {
        try
        {
            var account = this[accountNumber] ?? throw new KeyNotFoundException($"Рахунок {accountNumber} не знайдено.");

            if (account.Balance > 0)
                throw new InvalidOperationException($"Неможливо закрити рахунок {accountNumber}, оскільки на ньому залишилися кошти ({account.Balance:F2} UAH). Спочатку зніміть або перекажіть залишок.");

            Accounts.Remove(account);
            string info = $"Рахунок {accountNumber} ({account.OwnerName}) успішно закрито.";
            AccountClosed?.Invoke(this, info);

            return OperationResult<bool>.Success(info, true);
        }
        catch (Exception ex)
        {
            return OperationResult<bool>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Узагальнений метод фільтрації рахунків за конкретним похідним типом за допомогою LINQ.
    /// </summary>
    /// <typeparam name="T">Тип рахунку (похідний від <see cref="Account"/>).</typeparam>
    /// <returns>Список рахунків вказаного типу <see cref="List{T}"/>.</returns>
    public List<T> GetAccountsOfType<T>() where T : Account
    {
        return Accounts.OfType<T>().ToList();
    }

    /// <summary>
    /// Виконує пошук рахунків за довільним предикатом за допомогою LINQ.
    /// </summary>
    /// <param name="predicate">Умова відбору рахунків.</param>
    /// <returns>Відфільтрований список рахунків.</returns>
    public List<Account> GetAccountsByCondition(Func<Account, bool> predicate)
    {
        return Accounts.Where(predicate).ToList();
    }

    /// <summary>
    /// Здійснює переказ коштів між двома рахунками банку з перевіркою балансу та існування рахунків.
    /// </summary>
    /// <param name="sourceAccNum">Номер рахунку-відправника.</param>
    /// <param name="targetAccNum">Номер рахунку-отримувача.</param>
    /// <param name="amount">Сума переказу.</param>
    /// <returns>Узагальнений результат переказу <see cref="OperationResult{Decimal}"/>.</returns>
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

    /// <summary>
    /// Знаходить рахунок за його номером за допомогою LINQ.
    /// </summary>
    /// <param name="accountNumber">Номер рахунку для пошуку.</param>
    /// <returns>Знайдений рахунок або <c>null</c>.</returns>
    public Account? FindAccount(string accountNumber) =>
        Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
}