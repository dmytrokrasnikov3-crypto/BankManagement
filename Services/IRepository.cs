using System.Collections.Generic;
using System.Threading.Tasks;

namespace BankManagementWpf.Services;

/// <summary>
/// Узагальнений асинхронний інтерфейс сховища даних, що реалізує патерн Репозиторій та принцип інверсії залежностей (DIP).
/// </summary>
/// <typeparam name="T">Тип сутності, що зберігається у репозиторії.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Асинхронно завантажує всі сутності зі сховища.
    /// </summary>
    /// <returns>Завдання, що повертає список сутностей <see cref="List{T}"/>.</returns>
    Task<List<T>> LoadAllAsync();

    /// <summary>
    /// Асинхронно зберігає передану колекцію сутностей у сховище.
    /// </summary>
    /// <param name="items">Колекція сутностей для збереження.</param>
    /// <returns>Завдання, що повертає <c>true</c> у разі успішного збереження.</returns>
    Task<bool> SaveAllAsync(IEnumerable<T> items);
}