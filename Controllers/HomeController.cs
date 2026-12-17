using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;    // ← add this for ToListAsync()
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        private readonly AiReportService _aiService;

        // ← Fix 1: ONE constructor that takes BOTH dependencies
        public HomeController(ILogger<HomeController> logger, AppDbContext context, AiReportService aiService)
        {
            _logger = logger;
            _context = context;
            _aiService = aiService;
        }

        // ← Fix 2: add async and change return type to Task<IActionResult>
        public async Task<IActionResult> Index()
        {
            var visits = await (
                from v in _context.Visits
                join vte in _context.VTE
                    on v.VISIT_ID equals vte.VISIT_ID into vteGroup
                from vte in vteGroup.DefaultIfEmpty()
                join multi in _context.MULTIDISCIPLINARY
                    on v.VISIT_ID equals multi.VISIT_ID into multiGroup
                from multi in multiGroup.DefaultIfEmpty()
                select new
                {
                    VTE_STATUS = vte != null ? vte.STATUS : "N/A",
                    MULTI_STATUS = multi != null ? multi.STATUS : "N/A",
                    First_Name = v.FIRST_NAME,
                    Second_Name = v.SECOND_NAME,
                    Third_Name = v.THIRD_NAME
                }
            ).ToListAsync();

            int total = visits.Count;
            int complete = visits.Count(v =>
                v.VTE_STATUS == "Completed" && v.MULTI_STATUS == "Completed" && !string.IsNullOrEmpty(v.First_Name) && !string.IsNullOrEmpty(v.Second_Name) && !string.IsNullOrEmpty(v.Third_Name));
            int incomplete = visits.Count(v =>
                v.VTE_STATUS == "Not Completed" && v.MULTI_STATUS == "Not Completed" && (string.IsNullOrEmpty(v.First_Name) || string.IsNullOrEmpty(v.Second_Name) || string.IsNullOrEmpty(v.Third_Name)));
            int partial = total - complete - incomplete;

            ViewBag.Total = total;
            ViewBag.Complete = complete;
            ViewBag.Partial = partial;
            ViewBag.Incomplete = incomplete;
            ViewBag.FullName = User.FindFirstValue("FullName")
                              ?? User.Identity?.Name ?? "User";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        // ── NEW: Generate AI Report ──────────────────────
        [HttpPost]
        public async Task<IActionResult> GenerateReport()
        {
            // Step A — Collect audit data from SQL Server
            var visits = await (
                from v in _context.Visits
                join vte in _context.VTE
                    on v.VISIT_ID equals vte.VISIT_ID into vteGroup
                from vte in vteGroup.DefaultIfEmpty()
                join multi in _context.MULTIDISCIPLINARY
                    on v.VISIT_ID equals multi.VISIT_ID into multiGroup
                from multi in multiGroup.DefaultIfEmpty()
                select new
                {
                    DOCTOR_NAME = v.DOCTOR_NAME,
                    SPECIALITY = v.SPECIALITY,
                    PATIENT_TYPE = v.PATIENT_TYPE,
                    VISIT_DATE = v.VISIT_DATE,
                    VTE_STATUS = vte != null ? vte.STATUS : "N/A",
                    MULTI_STATUS = multi != null ? multi.STATUS : "N/A"
                }
            ).ToListAsync();

            // Step B — Calculate statistics
            int total = visits.Count;
            int complete = visits.Count(v =>
                v.VTE_STATUS == "Completed" && v.MULTI_STATUS == "Completed");
            int incomplete = visits.Count(v =>
                v.VTE_STATUS == "Not Completed" && v.MULTI_STATUS == "Not Completed");
            int partial = total - complete - incomplete;

            // Step C — Group by doctor
            var byDoctor = visits
                .GroupBy(v => v.DOCTOR_NAME)
                .Select(g => new
                {
                    Doctor = g.Key,
                    Total = g.Count(),
                    Complete = g.Count(v => v.VTE_STATUS == "Completed" &&
                                              v.MULTI_STATUS == "Completed"),
                    Incomplete = g.Count(v => v.VTE_STATUS == "Not Completed" &&
                                              v.MULTI_STATUS == "Not Completed")
                })
                .OrderByDescending(g => g.Incomplete)
                .Take(5)
                .ToList();

            // Step D — Group by specialty
            var bySpecialty = visits
                .GroupBy(v => v.SPECIALITY)
                .Select(g => new
                {
                    Specialty = g.Key,
                    Total = g.Count(),
                    Complete = g.Count(v => v.VTE_STATUS == "Completed" &&
                                              v.MULTI_STATUS == "Completed"),
                    Incomplete = g.Count(v => v.VTE_STATUS == "Not Completed" &&
                                              v.MULTI_STATUS == "Not Completed")
                })
                .OrderByDescending(g => g.Incomplete)
                .Take(5)
                .ToList();

            // Step E — Build prompt for Claude
            var doctorLines = string.Join("\n",
                byDoctor.Select(d =>
                    $"  - {d.Doctor}: {d.Total} visits, " +
                    $"{d.Complete} complete, {d.Incomplete} incomplete"));

            var specialtyLines = string.Join("\n",
                bySpecialty.Select(s =>
                    $"  - {s.Specialty}: {s.Total} visits, " +
                    $"{s.Complete} complete, {s.Incomplete} incomplete"));

            var prompt = $@"
You are a medical records audit analyst.
Analyze the following audit data and write a clear,
professional summary report in English.

AUDIT SUMMARY:
- Total visits:           {total}
- Complete records:       {complete} ({(total > 0 ? complete * 100 / total : 0)}%)
- Partially complete:     {partial}  ({(total > 0 ? partial * 100 / total : 0)}%)
- Incomplete records:     {incomplete} ({(total > 0 ? incomplete * 100 / total : 0)}%)

TOP 5 DOCTORS BY INCOMPLETE RECORDS:
{doctorLines}

TOP 5 SPECIALTIES BY INCOMPLETE RECORDS:
{specialtyLines}

Write a professional 3-paragraph summary that includes:
1. Overall audit status and completion rate
2. Which doctors and specialties need attention
3. Recommended actions to improve completion rates

Keep it concise and actionable.";

            // Step F — Send to Claude API and get response
            var report = await _aiService.GenerateSummary(prompt);

            // Step G — Return report as JSON to the view
            return Json(new { report });
        }
    }
}