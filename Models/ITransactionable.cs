using System.Collections.Generic;

namespace BankManagementWpf.Models;

/// <summary>
/// Визначає базовий інтерфейс для фінансових рахунків, що підтримують грошові транзакції та ведення історії.
/// </summary>
public interface ITransactionable : INotifiable
{
    /// <summary>
    /// Здійснює поповнення рахунку на вказану суму.
    /// </summary>
    /// <param name="amount">Сума поповнення (має бути більшою за нуль).</param>
    /// <param name="description">Текстовий опис або призначення платежу.</param>
    /// <returns><c>true</c>, якщо операція виконана успішно; інакше — <c>false</c>.</returns>
    bool Deposit(decimal amount, string description = "Поповнення рахунку");

    /// <summary>
    /// Здійснює списання коштів із рахунку.
    /// </summary>
    /// <param name="amount">Сума для зняття (має бути більшою за нуль).</param>
    /// <param name="description">Текстовий опис операції зняття.</param>
    /// <returns><c>true</c>, якщо списання пройшло успішно; інакше — <c>false</c>.</returns>
    bool Withdraw(decimal amount, string description = "Зняття коштів");

    /// <summary>
    /// Повертає колекцію всіх проведених операцій за рахунком у режимі лише для читання.
    /// </summary>
    /// <returns>Список транзакцій типу <see cref="IReadOnlyList{Transaction}"/>.</returns>
    IReadOnlyList<Transaction> GetTransactionHistory();
}