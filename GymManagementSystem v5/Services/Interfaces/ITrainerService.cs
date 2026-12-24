using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
    Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
    Task<ServiceResult> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
    Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);
    Task<ServiceResult> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default);
    Task<ServiceResult> DeleteTrainerAsync(int id, CancellationToken ct = default);
}
