using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
public class VisitsController : Controller
{
    private readonly AppDbContext _context;

    public VisitsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? start_date, string? end_date, string? patient_type, string? doctor_name, string? specialty, string? md_status)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var fullName = User.FindFirstValue("FullName") ?? User.Identity?.Name;
        var isAdmin = User.FindFirstValue("IsAdmin") == "True";

        ViewBag.FullName = fullName;
        ViewBag.IsAdmin = isAdmin;
        // Parse dd/mm/yyyy manually
        DateOnly? parsedStartDate = null;
        DateOnly? parsedEndDate = null;
        if (!string.IsNullOrEmpty(start_date))
        {
            if (DateOnly.TryParseExact(start_date, "d/M/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var sd))
            {
                parsedStartDate = sd;
            }
        }

        if (!string.IsNullOrEmpty(end_date))
        {
            if (DateOnly.TryParseExact(end_date, "d/M/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var ed))
            {
                parsedEndDate = ed;
            }
        }
        var query = (
            from v in _context.Visits
            join vte in _context.VTE
                on v.VISIT_ID equals vte.VISIT_ID into vteGroup

            from vte in vteGroup.DefaultIfEmpty()  // LEFT JOIN
            join multi in _context.MULTIDISCIPLINARY
                on v.VISIT_ID equals multi.VISIT_ID into multiGroup

            from multi in multiGroup.DefaultIfEmpty()  // LEFT JOIN
            select new VisitJoinViewModel
            {
                VISIT_ID = v.VISIT_ID,
                MRN = v.MRN,
                FIRST_NAME = v.FIRST_NAME,
                SECOND_NAME = v.SECOND_NAME,
                THIRD_NAME = v.THIRD_NAME,
                DOCTOR_NAME = v.DOCTOR_NAME,
                SPECIALITY = v.SPECIALITY,
                PATIENT_TYPE = v.PATIENT_TYPE,
                VISIT_DATE = v.VISIT_DATE,
                VTE_STATUS = vte != null ? vte.STATUS : "N/A",
                MULTI_STATUS = multi != null ? multi.STATUS : "N/A"
            }
        ).AsQueryable();

        // Use parsed dates for filtering
        if (parsedStartDate.HasValue)
            query = query.Where(v => v.VISIT_DATE >= parsedStartDate.Value);

        if (parsedEndDate.HasValue)
            query = query.Where(v => v.VISIT_DATE <= parsedEndDate.Value);


        if (!string.IsNullOrEmpty(patient_type))
        {
            query = query.Where(v => v.PATIENT_TYPE == patient_type);
        }

        if (!string.IsNullOrEmpty(doctor_name))
        {
            query = query.Where(v => v.DOCTOR_NAME != null && v.DOCTOR_NAME.Contains(doctor_name));
        }

        if (!string.IsNullOrEmpty(specialty))
        {
            query = query.Where(v => v.SPECIALITY != null && v.SPECIALITY.Contains(specialty));
        }

        // Execute query and fetch results
        var result = await query.ToListAsync();

        // Get status of vte and multi and name
        foreach (var row in result)
        {
            var (baseStatus, fullStatus) = GetMDStatus(
                row.VTE_STATUS,
                row.MULTI_STATUS,
                GetNameStatus(row.FIRST_NAME, row.SECOND_NAME, row.THIRD_NAME)
            );
            row.MDStatusBase = baseStatus;
            row.MDStatus = fullStatus;
        }
        // search by md status
        if (!string.IsNullOrEmpty(md_status))
        {
            result = result.Where(v => v.MDStatusBase == md_status).ToList();
        }

        ViewBag.countComplete = result.Count(row => row.MDStatusBase == "Complete");
        ViewBag.countPartially = result.Count(row => row.MDStatusBase == "Partially Complete");
        ViewBag.countIncomplete = result.Count(row => row.MDStatusBase == "Incomplete");

        return View(result);
    }
    // Comparison logic between status
    private (string Base, string Full) GetMDStatus(string? vteStatus, string? multiStatus, List<string> nameStatus)
    {
        if (vteStatus == "Completed" && multiStatus == "Completed")
        {
            if (nameStatus[0] == "Completed")
            {
                return ("Complete", "No Missing Parts");
            }
            else if (nameStatus[0] == "Not Completed")
            {
                return ("Partially Complete", nameStatus[1]);
            }
        }

        if (vteStatus == "Completed" && multiStatus == "Not Completed")
        {
            if (nameStatus[0] == "Completed")
            {
                return ("Partially Complete", nameStatus[1] + " Multidisciplinary");
            }
            else if (nameStatus[0] == "Not Completed")
            {
                return ("Partially Complete", nameStatus[1] + ", Multidisciplinary");
            }
        }

        if (vteStatus == "Not Completed" && multiStatus == "Completed")
        {
            if (nameStatus[0] == "Completed")
            {
                return ("Partially Complete", nameStatus[1] + " VTE");
            }
            else if (nameStatus[0] == "Not Completed")
            {
                return ("Partially Complete", nameStatus[1] + ", VTE");
            }
        }

        if (vteStatus == "Not Completed" && multiStatus == "Not Completed")
        {
            if (nameStatus[0] == "Completed")
            {
                return ("Partially Complete", nameStatus[1] + " VTE, Multidisciplinary");
            }
            else if (nameStatus[0] == "Not Completed")
            {
                return ("Incomplete", nameStatus[1] + ", VTE, Multidisciplinary");
            }
        }
        return ("No Data Found", "No Data Found");
    }

    private List<string> GetNameStatus(string? first_name, string? second_name, string? third_name)
    {
        var missingFields = new List<string>();

        if (string.IsNullOrEmpty(first_name))
        {
            missingFields.Add("First Name");
        }
        if (string.IsNullOrEmpty(second_name))
        {
            missingFields.Add("Second Name");
        }
        if (string.IsNullOrEmpty(third_name))
        {
            missingFields.Add("Third Name");
        }
        if (missingFields.Count > 0)
        {
            var text = "" + string.Join(", ", missingFields);
            return ["Not Completed", text];
        }
        return ["Completed", ""];
    }

    // POST: /Visits/ToggleVTE
    [HttpPost]
    public async Task<IActionResult> ToggleVTE(int visitId)
    {
        var vte = await _context.VTE.FirstOrDefaultAsync(v => v.VISIT_ID == visitId);

        if (vte == null)
        {
            // No record exists — create one as Not Completed
            vte = new VTE { VISIT_ID = visitId, STATUS = "Completed" };
            _context.VTE.Add(vte);
        }
        else
        {
            // Toggle between Completed and Not Completed
            vte.STATUS = vte.STATUS == "Completed" ? "Not Completed" : "Completed";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index",
            new
            {
                start_date = Request.Form["start_date"],
                end_date = Request.Form["end_date"],
                patient_type = Request.Form["patient_type"],
                doctor_name = Request.Form["doctor_name"],
                specialty = Request.Form["specialty"],
                md_status = Request.Form["md_status"]
            });
    }

    // POST: /Visits/ToggleMulti
    [HttpPost]
    public async Task<IActionResult> ToggleMulti(int visitId)
    {
        var multi = await _context.MULTIDISCIPLINARY
            .FirstOrDefaultAsync(m => m.VISIT_ID == visitId);

        if (multi == null)
        {
            multi = new MULTIDISCIPLINARY { VISIT_ID = visitId, STATUS = "Completed" };
            _context.MULTIDISCIPLINARY.Add(multi);
        }
        else
        {
            multi.STATUS = multi.STATUS == "Completed" ? "Not Completed" : "Completed";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index",
            new
            {
                start_date = Request.Form["start_date"],
                end_date = Request.Form["end_date"],
                patient_type = Request.Form["patient_type"],
                doctor_name = Request.Form["doctor_name"],
                specialty = Request.Form["specialty"],
                md_status = Request.Form["md_status"]
            });
    }

}
