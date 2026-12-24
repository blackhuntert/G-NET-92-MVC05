using System.Linq.Expressions;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem_v5;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class MembershipRepository : IMembershipRepository
{
    private readonly gymDbContext _dbContext;

    public MembershipRepository(gymDbContext dbContext) => _dbContext = dbContext;

    public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default) =>
        await _dbContext.MemberShips.AnyAsync(predicate, ct);
}
