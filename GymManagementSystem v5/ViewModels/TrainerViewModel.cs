namespace GymManagementSystem.ViewModels;

// Used by Trainer/Index: already formatted, the view just prints it
public class TrainerViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Specialty { get; set; } = default!;
    public string Address { get; set; } = default!;

    // "Mohamed Ahmed" -> "MA"
    public string Initials => string.Concat(
        (Name ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(w => char.ToUpper(w[0])));
}
