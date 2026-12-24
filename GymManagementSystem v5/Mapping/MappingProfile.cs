using System.Text.RegularExpressions;
using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapMember();
        MapTrainer();
    }

    private void MapMember()
    {
        // Entity -> ViewModels (Index / Details)
        CreateMap<Member, MemberViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));

        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.Address.BuildingNumber + " - " + s.Address.Street + " - " + s.Address.City))
            .ForMember(d => d.PlanName, o => o.MapFrom((s, d) => CurrentMembership(s)?.Plan.Name))
            .ForMember(d => d.MembershipStartDate, o => o.MapFrom((s, d) => CurrentMembership(s)?.StartDate.ToShortDateString()))
            .ForMember(d => d.MembershipEndDate, o => o.MapFrom((s, d) => CurrentMembership(s)?.EndDate.ToShortDateString()))
            .ForMember(d => d.MembershipStatus, o => o.MapFrom((s, d) =>
                CurrentMembership(s) is { } ms ? (ms.StartDate <= DateTime.Now ? "Active" : "Upcoming") : null));

        // Create: flat form -> entity with an owned Address
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber!.Value,
                Street = s.Street,
                City = s.City
            }));

        // Edit form: entity -> form
        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        // Update: copy ONTO the loaded entity (Map(source, destination))
        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber!.Value;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }

    private void MapTrainer()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(d => d.Specialty, o => o.MapFrom(s => SpecialtyText(s.Specilaties.ToString())))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.Address.BuildingNumber + " - " + s.Address.Street + " - " + s.Address.City));

        CreateMap<Trainer, TrainerDetailsViewModel>()
            .IncludeBase<Trainer, TrainerViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.HireDate, o => o.MapFrom(s => s.HireDate.ToShortDateString()))
            .ForMember(d => d.SessionsCount, o => o.MapFrom(s => s.Sessions.Count));

        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(d => d.Specilaties, o => o.MapFrom(s => s.Specialty!.Value))
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber!.Value,
                Street = s.Street,
                City = s.City
            }));

        CreateMap<Trainer, UpdateTrainerViewModel>()
            .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specilaties))
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        CreateMap<UpdateTrainerViewModel, Trainer>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .ForMember(d => d.Specilaties, o => o.MapFrom(s => s.Specialty!.Value))
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber!.Value;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }

    // The membership running now, otherwise the next upcoming one
    private static MemberShip? CurrentMembership(Member member)
    {
        var now = DateTime.Now;
        return member.MemberShips
                   .Where(ms => ms.StartDate <= now && ms.EndDate > now)
                   .OrderByDescending(ms => ms.EndDate)
                   .FirstOrDefault()
               ?? member.MemberShips
                   .Where(ms => ms.StartDate > now)
                   .OrderBy(ms => ms.StartDate)
                   .FirstOrDefault();
    }

    // "GeneralFitness" -> "General Fitness"
    private static string SpecialtyText(string value) => Regex.Replace(value, "(?<!^)([A-Z])", " $1");
}
