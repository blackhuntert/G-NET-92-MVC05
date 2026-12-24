using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService) => _memberService = memberService;

    // GET /Member
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var members = await _memberService.GetAllMembersAsync(ct);
        return View(members);
    }

    // GET /Member/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        if (member is null) return MemberNotFound();
        return View(member);
    }

    // GET /Member/Create
    [HttpGet]
    public IActionResult Create() => View(new CreateMemberViewModel());

    // POST /Member/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _memberService.CreateMemberAsync(model, ct);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(result.Field, result.Error!);
        return View(model);
    }

    // GET /Member/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var model = await _memberService.GetMemberToUpdateAsync(id, ct);
        if (model is null) return MemberNotFound();
        return View(model);
    }

    // POST /Member/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _memberService.UpdateMemberAsync(id, model, ct);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(result.Field, result.Error!);
        return View(model);
    }

    // GET /Member/Delete/5  (confirmation page only, nothing is deleted here)
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        if (member is null) return MemberNotFound();
        return View(member);
    }

    // POST /Member/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        var result = await _memberService.DeleteMemberAsync(id, ct);
        if (result.Success) TempData["SuccessMessage"] = "Member deleted successfully";
        else TempData["ErrorMessage"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    private IActionResult MemberNotFound()
    {
        TempData["ErrorMessage"] = "Member not found";
        return RedirectToAction(nameof(Index));
    }
}
