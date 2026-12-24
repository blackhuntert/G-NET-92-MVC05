using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService) => _trainerService = trainerService;

    // GET /Trainer
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var trainers = await _trainerService.GetAllTrainersAsync(ct);
        return View(trainers);
    }

    // GET /Trainer/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
        if (trainer is null) return TrainerNotFound();
        return View(trainer);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateTrainerViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _trainerService.CreateTrainerAsync(model, ct);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(result.Field, result.Error!);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
        if (model is null) return TrainerNotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _trainerService.UpdateTrainerAsync(id, model, ct);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Trainer updated successfully";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(result.Field, result.Error!);
        return View(model);
    }

    // GET: confirmation page only, nothing is deleted here
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
        if (trainer is null) return TrainerNotFound();
        return View(trainer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        var result = await _trainerService.DeleteTrainerAsync(id, ct);
        if (result.Success) TempData["SuccessMessage"] = "Trainer deleted successfully";
        else TempData["ErrorMessage"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    private IActionResult TrainerNotFound()
    {
        TempData["ErrorMessage"] = "Trainer not found";
        return RedirectToAction(nameof(Index));
    }
}
