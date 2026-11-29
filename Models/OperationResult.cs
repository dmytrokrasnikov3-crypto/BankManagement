namespace BankManagementWpf.Models;

// Узагальнений клас (Generic) для повернення результату операції з даними типу T
public class OperationResult<T>
{
    public bool IsSuccess { get; }
    public string Message { get; }
    public T? Data { get; }

    public OperationResult(bool isSuccess, string message, T? data = default)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    public static OperationResult<T> Success(string message, T? data = default)
        => new OperationResult<T>(true, message, data);

    public static OperationResult<T> Failure(string message)
        => new OperationResult<T>(false, message);
}