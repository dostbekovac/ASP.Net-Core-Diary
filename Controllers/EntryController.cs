using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kundalik.Data;
using Kundalik.Models;

namespace Kundalik.Controllers;

[Authorize]
public class EntryController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public EntryController(ApplicationDbContext db, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index(string? q, string? category)
    {
        var userId = _userManager.GetUserId(User);
        var entries = _db.Entries.Where(e => e.UserId == userId);

        if (!string.IsNullOrEmpty(q))
            entries = entries.Where(e => e.Title.Contains(q));
        if (!string.IsNullOrEmpty(category))
            entries = entries.Where(e => e.Category == category);

        ViewBag.Query = q;
        ViewBag.Category = category;
        return View(await entries.OrderByDescending(e => e.CreatedAt).ToListAsync());
    }

    public IActionResult Create() => View(new Entry());

    [HttpPost]
    public async Task<IActionResult> Create(Entry entry, IFormFile? image, IFormFile? file)
    {
        if (!ModelState.IsValid) return View(entry);

        entry.UserId = _userManager.GetUserId(User)!;
        entry.CreatedAt = DateTime.Now;
        entry.UpdatedAt = DateTime.Now;

        if (image != null && image.Length > 0)
            entry.ImagePath = await SaveFile(image, "images");
        if (file != null && file.Length > 0)
            entry.FilePath = await SaveFile(file, "files");

        _db.Entries.Add(entry);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Yozuv saqlandi!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Detail(int id)
    {
        var userId = _userManager.GetUserId(User);
        var entry = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (entry == null) return NotFound();
        return View(entry);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);
        var entry = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (entry == null) return NotFound();
        return View(entry);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Entry updated, IFormFile? image, IFormFile? file)
    {
        var userId = _userManager.GetUserId(User);
        var entry = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (entry == null) return NotFound();

        entry.Title = updated.Title;
        entry.Content = updated.Content;
        entry.Category = updated.Category;
        entry.UpdatedAt = DateTime.Now;

        if (image != null && image.Length > 0)
            entry.ImagePath = await SaveFile(image, "images");
        if (file != null && file.Length > 0)
            entry.FilePath = await SaveFile(file, "files");

        await _db.SaveChangesAsync();
        TempData["Success"] = "Yozuv yangilandi!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        var entry = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (entry == null) return NotFound();
        return View(entry);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);
        var entry = await _db.Entries.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (entry != null)
        {
            _db.Entries.Remove(entry);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Yozuv o'chirildi!";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveFile(IFormFile file, string folder)
    {
        var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadsPath);
        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        var fullPath = Path.Combine(uploadsPath, fileName);
        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/uploads/{folder}/{fileName}";
    }
}