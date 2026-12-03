namespace BankManagementWpf.Models;

/// <summary>
/// Узагальнений клас-обгортка для повернення результату виконання операції разом із повідомленням та даними типу <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">Тип корисних даних, що повертаються у разі успіху.</typeparam>
public class OperationResult<T>
{
    /// <summary>
    /// Вказує, чи завершилася операція успішно.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Текстове повідомлення про результат або причину помилки.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Повернуті дані результату типу <typeparamref name="T"/> (може бути <c>null</c> при помилці).
    /// </summary>
    public T? Data { get; }

    /// <summary>
    /// Ініціалізує новий екземпляр результату операції <see cref="OperationResult{T}"/>.
    /// </summary>
    /// <param name="isSuccess">Статус успішності.</param>
    /// <param name="message">Повідомлення для користувача або журналу.</param>
    /// <param name="data">Додаткові дані результату.</param>
    public OperationResult(bool isSuccess, string message, T? data = default)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    /// <summary>
    /// Створює об'єкт успішного результату операції.
    /// </summary>
    /// <param name="message">Повідомлення про успіх.</param>
    /// <param name="data">Повернуті дані.</param>
    /// <returns>Екземпляр <see cref="OperationResult{T}"/> зі статусом <c>true</c>.</returns>
    public static OperationResult<T> Success(string message, T? data = default)
        => new OperationResult<T>(true, message, data);

    /// <summary>
    /// Створює об'єкт неуспішного результату операції.
    /// </summary>
    /// <param name="message">Опис помилки.</param>
    /// <returns>Екземпляр <see cref="OperationResult{T}"/> зі статусом <c>false</c>.</returns>
    public static OperationResult<T> Failure(string message)
        => new OperationResult<T>(false, message);
}