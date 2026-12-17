using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class TasksController : Controller
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";

        List<AssignedTasks> tasks;

        if (isAdmin)
        {
            tasks = await _context.AssignedTasks
                .Include(t => t.User)
                .OrderByDescending(t => t.ASSIGNED_DATE)
                .ToListAsync();
        }
        else
        {
            tasks = await _context.AssignedTasks
                .Where(t => t.USER_ID == userId)
                .OrderByDescending(t => t.ASSIGNED_DATE)
                .ToListAsync();
        }

        // Pass users list for admin add form
        if (isAdmin)
        {
            ViewBag.Users = await _context.SystemUsers.ToListAsync();
        }

        ViewData["DisplayName"] = User.FindFirstValue("FullName")
                               ?? User.Identity?.Name;
        ViewData["IsAdmin"] = isAdmin;

        return View(tasks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";

        AssignedTasks? task;

        if (isAdmin)
            task = await _context.AssignedTasks
                .FirstOrDefaultAsync(t => t.TASK_ID == id);
        else
            task = await _context.AssignedTasks
                .FirstOrDefaultAsync(t => t.TASK_ID == id && t.USER_ID == userId);

        if (task == null) return NotFound();

        task.IS_COMPLETED = !task.IS_COMPLETED;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // ── Add task (admin only) ────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int userId, string note, string assignedDate)
    {
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";
        if (!isAdmin) return Forbid();

        if (!string.IsNullOrEmpty(note) && userId > 0)
        {
            DateTime parsedDate = DateTime.Now;

            DateTime.TryParseExact(
                assignedDate,
                new[] { "d-M-yyyy", "dd-MM-yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out parsedDate);
            var task = new AssignedTasks
            {
                USER_ID = userId,
                NOTE = note,
                ASSIGNED_DATE = parsedDate,
                IS_COMPLETED = false
            };
            _context.AssignedTasks.Add(task);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Task added successfully!";
        }

        return RedirectToAction("Index");
    }

    // ── Edit task GET (admin only) ───────────────────
    public async Task<IActionResult> Edit(int id)
    {
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";
        if (!isAdmin) return Forbid();

        var task = await _context.AssignedTasks.FindAsync(id);
        if (task == null) return NotFound();

        ViewBag.Users = await _context.SystemUsers.ToListAsync();
        return View(task);
    }

    // ── Edit task POST (admin only) ──────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, int userId,
                                          string note, string assignedDate)
    {
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";
        if (!isAdmin) return Forbid();

        var task = await _context.AssignedTasks.FindAsync(id);
        if (task == null) return NotFound();

        task.USER_ID = userId;
        task.NOTE = note;
        // Parse dd-MM-yyyy from flatpickr
        if (DateTime.TryParseExact(
                assignedDate,
                new[] { "d-M-yyyy", "dd-MM-yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var parsedDate))
        {
            task.ASSIGNED_DATE = parsedDate;
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = "Task updated successfully!";

        return RedirectToAction("Index");
    }

    // ── Delete task (admin only) ─────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";
        if (!isAdmin) return Forbid();

        var task = await _context.AssignedTasks.FindAsync(id);
        if (task == null) return NotFound();

        _context.AssignedTasks.Remove(task);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Task deleted successfully!";

        return RedirectToAction("Index");
    }
}