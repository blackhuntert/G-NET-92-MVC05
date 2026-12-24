using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    Task<ServiceResult> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
    Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
    Task<ServiceResult> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
    Task<ServiceResult> DeleteMemberAsync(int id, CancellationToken ct = default);
}
