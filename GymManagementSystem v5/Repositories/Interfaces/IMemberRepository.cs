using System.Linq.Expressions;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
    Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);          // read only, with memberships
    Task<Member?> GetByIdForUpdateAsync(int id, CancellationToken ct = default); // tracked by EF
    Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
    Task<int> AddAsync(Member member, CancellationToken ct = default);
    Task<int> UpdateAsync(Member member, CancellationToken ct = default);
    Task<int> DeleteAsync(Member member, CancellationToken ct = default);
}
