using System.Collections.Generic;
using System.Threading.Tasks;

namespace BankManagementWpf.Services;

// Узагальнений асинхронний інтерфейс репозиторію (Generic + DIP)
public interface IRepository<T> where T : class
{
    Task<List<T>> LoadAllAsync();
    Task<bool> SaveAllAsync(IEnumerable<T> items);
}