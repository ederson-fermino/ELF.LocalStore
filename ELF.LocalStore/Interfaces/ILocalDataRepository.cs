using ELF.LocalStore.Models;

namespace ELF.LocalStore.Interfaces;

public interface ILocalDataRepository
{
    Task<IEnumerable<LocalData>> GetAllAsync();
    Task<LocalData> GetByIdAsync(int id);
    Task<LocalData> AddAsync(LocalData data);
    Task UpdateAsync(LocalData data);
    Task DeleteAsync(int id);
}
