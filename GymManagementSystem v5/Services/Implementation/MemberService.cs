using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Implementation;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<MemberViewModel>>(members);
    }

    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(id, ct);
        if (member is null) return null;

        // membership fields (plan, dates, status) are mapped in MappingProfile
        return _mapper.Map<MemberDetailsViewModel>(member);
    }

    public async Task<ServiceResult> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
    {
        var email = model.Email.Trim();
        if (await _memberRepository.AnyAsync(m => m.Email == email, ct))
            return ServiceResult.Fail("This email is already used by another member", nameof(model.Email));
        if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
            return ServiceResult.Fail("This phone is already used by another member", nameof(model.Phone));

        var member = _mapper.Map<Member>(model);
        member.Name = model.Name.Trim();
        member.Email = email;

        return await _memberRepository.AddAsync(member, ct) > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Member failed to be created");
    }

    public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdAsync(id, ct);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }

    public async Task<ServiceResult> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
    {
        var member = await _memberRepository.GetByIdForUpdateAsync(id, ct);
        if (member is null) return ServiceResult.Fail("Member not found");

        var email = model.Email.Trim();
        if (await _memberRepository.AnyAsync(m => m.Email == email && m.Id != id, ct))
            return ServiceResult.Fail("This email is already used by another member", nameof(model.Email));
        if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
            return ServiceResult.Fail("This phone is already used by another member", nameof(model.Phone));

        _mapper.Map(model, member);   // copy onto the loaded entity: Id, DateOfBirth, Gender... stay as they were
        member.Email = email;
        member.UpdatedAt = DateTime.Now;

        return await _memberRepository.UpdateAsync(member, ct) > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Member failed to update");
    }

    public async Task<ServiceResult> DeleteMemberAsync(int id, CancellationToken ct = default)
    {
        var details = await _memberRepository.GetByIdAsync(id, ct);
        if (details is null) return ServiceResult.Fail("Member not found");

        if (details.MemberShips.Any(ms => ms.EndDate > DateTime.Now))
            return ServiceResult.Fail("A member with an active or upcoming membership can't be deleted");

        var member = await _memberRepository.GetByIdForUpdateAsync(id, ct);
        if (member is null) return ServiceResult.Fail("Member not found");

        return await _memberRepository.DeleteAsync(member, ct) > 0
            ? ServiceResult.Ok()
            : ServiceResult.Fail("Member failed to be deleted");
    }
}
