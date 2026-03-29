using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kundalik.Data;
using Kundalik.Models;

namespace Kundalik.Controllers;

[Authorize]
public class ReminderController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public ReminderController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var reminders = await _db.Reminders
            .Where(r => r.UserId == userId)
            .OrderBy(r => r.IsDone)
            .ThenBy(r => r.Deadline)
            .ToListAsync();
        return View(reminders);
    }

    public IActionResult Create() => View(new Reminder());

    [HttpPost]
    public async Task<IActionResult> Create(Reminder reminder)
    {
        if (reminder.Deadline < DateTime.Now)
            ModelState.AddModelError("Deadline", "O'tgan vaqtga eslatma qo'yib bo'lmaydi!");

        if (!ModelState.IsValid) return View(reminder);

        reminder.UserId = _userManager.GetUserId(User)!;
        reminder.CreatedAt = DateTime.Now;
        _db.Reminders.Add(reminder);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Eslatma saqlandi!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MarkDone(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reminder = await _db.Reminders.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (reminder != null)
        {
            reminder.IsDone = true;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Bajarildi!";
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reminder = await _db.Reminders.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (reminder == null) return NotFound();
        return View(reminder);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);
        var reminder = await _db.Reminders.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (reminder != null)
        {
            _db.Reminders.Remove(reminder);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Eslatma o'chirildi!";
        }
        return RedirectToAction(nameof(Index));
    }
}