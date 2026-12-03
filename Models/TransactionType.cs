namespace BankManagementWpf.Models;

/// <summary>
/// Перелічення можливих типів банківських фінансових операцій.
/// </summary>
public enum TransactionType
{
    /// <summary>
    /// Зарахування (поповнення) коштів на рахунок.
    /// </summary>
    Deposit,

    /// <summary>
    /// Списання (зняття) коштів із рахунку.
    /// </summary>
    Withdrawal,

    /// <summary>
    /// Переказ коштів між двома рахунками.
    /// </summary>
    Transfer
}