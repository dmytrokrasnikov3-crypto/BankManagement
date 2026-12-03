using System;

namespace BankManagementWpf.Models;

/// <summary>
/// Визначає контракт для сутностей, здатних надсилати текстові сповіщення через механізм подій.
/// </summary>
public interface INotifiable
{
    /// <summary>
    /// Подія, що виникає при формуванні нового сповіщення (успішна операція, помилка або попередження).
    /// </summary>
    event EventHandler<string>? NotificationOccurred;
}