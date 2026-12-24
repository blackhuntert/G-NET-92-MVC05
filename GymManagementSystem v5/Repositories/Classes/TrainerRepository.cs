using System.Linq.Expressions;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes;

public class TrainerRepository : ITrainerRepository
{
    private readonly GymDbContext _dbContext;

    public TrainerRepository(GymDbContext dbContext) => _dbContext = dbContext;

    public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default) =>
        await _dbContext.Trainers.AsNoTracking().OrderBy(t => t.Name).ToListAsync(ct);

    public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Trainers.AsNoTracking().Include(t => t.Sessions).FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<Trainer?> GetByIdForUpdateAsync(int id, CancellationToken ct = default) =>
        await _dbContext.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default) =>
        await _dbContext.Trainers.AnyAsync(predicate, ct);

    public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
    {
        await _dbContext.Trainers.AddAsync(trainer, ct);
        return await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default) =>
        await _dbContext.SaveChangesAsync(ct); // the entity is already tracked

    public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
    {
        _dbContext.Trainers.Remove(trainer);
        return await _dbContext.SaveChangesAsync(ct);
    }
}
