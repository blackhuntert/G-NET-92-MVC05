using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface ITrainerRepository
{
    Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
    Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);          // read only, with sessions
    Task<Trainer?> GetByIdForUpdateAsync(int id, CancellationToken ct = default); // tracked by EF
    Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
    Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
    Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default);
    Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
}
