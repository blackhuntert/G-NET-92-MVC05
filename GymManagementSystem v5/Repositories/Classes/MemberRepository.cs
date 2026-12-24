using System.Linq.Expressions;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem_v5;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MemberRepository : IMemberRepository
{
    private readonly gymDbContext _dbContext;

    public MemberRepository(gymDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.Members.AsNoTracking().OrderBy(m => m.Name).ToListAsync(ct);

    public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Members
            .AsNoTracking()
            .Include(m => m.MemberShips).ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<Member?> GetByIdForUpdateAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Members.FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default) =>
        await _dbContext.Members.AnyAsync(predicate, ct);

    public async Task<int> AddAsync(Member member, CancellationToken ct = default)
    {
        await _dbContext.Members.AddAsync(member, ct);
        return await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<int> UpdateAsync(Member member, CancellationToken ct = default) =>
        await _dbContext.SaveChangesAsync(ct); // the entity is already tracked

    public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
    {
        _dbContext.Members.Remove(member);
        return await _dbContext.SaveChangesAsync(ct);
    }
}
