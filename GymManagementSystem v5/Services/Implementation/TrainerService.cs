using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Implementation;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainerRepository;
    private readonly IMapper _mapper;

    public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
    {
        _trainerRepository = trainerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
    {
        var trainers = await _trainerRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
    }

    public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id, ct);
        return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
    }

    public async Task<ServiceResult> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
    {
        var email = model.Email.Trim();
        if (await _trainerRepository.AnyAsync(t => t.Email == email, ct))
            return ServiceResult.Fail("This email is already used by another trainer", nameof(model.Email));
        if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
            return ServiceResult.Fail("This phone is already used by another trainer", nameof(model.Phone));

        var trainer = _mapper.Map<Trainer>(model);
        trainer.Name = model.Name.Trim();
        trainer.Email = email;
        trainer.HireDate = DateTime.Now;   // set automatically, not from the form

        return await _trainerRepository.AddAsync(trainer, ct) > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Trainer failed to be created");
    }

    public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
    {
        var trainer = await _trainerRepository.GetByIdAsync(id, ct);
        return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
    }

    public async Task<ServiceResult> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
    {
        var trainer = await _trainerRepository.GetByIdForUpdateAsync(id, ct);
        if (trainer is null) return ServiceResult.Fail("Trainer not found");

        var email = model.Email.Trim();
        if (await _trainerRepository.AnyAsync(t => t.Email == email && t.Id != id, ct))
            return ServiceResult.Fail("This email is already used by another trainer", nameof(model.Email));
        if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
            return ServiceResult.Fail("This phone is already used by another trainer", nameof(model.Phone));

        _mapper.Map(model, trainer);   // copy onto the loaded entity: Id, DateOfBirth, Gender, HireDate stay as they were
        trainer.Email = email;
        trainer.UpdatedAt = DateTime.Now;

        return await _trainerRepository.UpdateAsync(trainer, ct) > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Trainer failed to update");
    }

    public async Task<ServiceResult> DeleteTrainerAsync(int id, CancellationToken ct = default)
    {
        var details = await _trainerRepository.GetByIdAsync(id, ct);
        if (details is null) return ServiceResult.Fail("Trainer not found");

        // Keeps the schedule history intact
        if (details.Sessions.Any())
            return ServiceResult.Fail("A trainer who has sessions on record (past or upcoming) can't be deleted");

        var trainer = await _trainerRepository.GetByIdForUpdateAsync(id, ct);
        if (trainer is null) return ServiceResult.Fail("Trainer not found");

        return await _trainerRepository.DeleteAsync(trainer, ct) > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Trainer failed to be deleted");
    }
}
