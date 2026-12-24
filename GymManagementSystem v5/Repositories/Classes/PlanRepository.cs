using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem_v5;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class PlanRepository : IPlanRepository
{
    private readonly gymDbContext _dbContext;

    public PlanRepository(gymDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

    public async Task<Plan?> GetPlanbyIdAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Plans.FindAsync(new object[] { id }, ct);

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default) =>
        await _dbContext.Plans.AnyAsync(p => p.Name == name, ct);

    public async Task<int> AddAsync(Plan plan, CancellationToken ct = default)
    {
        await _dbContext.Plans.AddAsync(plan, ct);
        return await _dbContext.SaveChangesAsync(ct);
    }

    // Returns the number of affected rows (0 = nothing saved)
    public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
    {
        _dbContext.Plans.Update(plan);
        return await _dbContext.SaveChangesAsync(ct);
    }
}
