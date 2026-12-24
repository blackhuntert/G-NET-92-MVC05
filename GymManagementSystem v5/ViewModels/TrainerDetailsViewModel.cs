namespace GymManagementSystem.ViewModels;

public class TrainerDetailsViewModel : TrainerViewModel
{
    public string Gender { get; set; } = default!;
    public string DateOfBirth { get; set; } = default!;
    public string HireDate { get; set; } = default!;
    public int SessionsCount { get; set; }
}
