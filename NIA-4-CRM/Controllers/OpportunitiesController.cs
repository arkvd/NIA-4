using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.CustomControllers;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using NIA_4_CRM.Utilities;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;

namespace NIA_4_CRM.Controllers
{
    [Authorize]
    public class OpportunitiesController : CognizantController
    {
        private readonly CrmContext _context;

        public OpportunitiesController(CrmContext context)
        {
            _context = context;
        }

        // GET: Opportunities
        public async Task<IActionResult> Index(string? SearchString, int? OpportunityStatusID, int? page, int? pageSizeID,
            string? actionButton, string sortDirection = "asc", string sortField = "Name")
        {
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "Name", "Status" };
            // Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            // Then in each "test" for filtering, add to the count of Filters applied

            PopulateDropDownLists(); // Data for Foreign Key Filter DDLs

            // Start with Includes to ensure related entities are loaded
            var opportunities = _context.Opportunities
                .Include(o => o.OpportunityStatus)
                .AsNoTracking();

            // Apply filters based on the provided parameters
            if (OpportunityStatusID.HasValue)
            {
                if (OpportunityStatusID == -1) // Special value for "Archived"
                {
                    opportunities = opportunities.Where(o => o.IsArchived);
                }
                else
                {
                    opportunities = opportunities.Where(o => o.OpportunityStatusID == OpportunityStatusID && !o.IsArchived);
                }
                numberFilters++;
            }
            else
            {
                // Default behavior - only show non-archived opportunities
                opportunities = opportunities.Where(o => !o.IsArchived);
            }

            if (!String.IsNullOrEmpty(SearchString))
            {
                opportunities = opportunities.Where(o => o.OpportunityName.ToUpper().Contains(SearchString.ToUpper()));
                numberFilters++;
            }

            // Give feedback about the state of the filters
            if (numberFilters != 0)
            {
                // Toggle the Open/Closed state of the collapse depending on if we are filtering
                ViewData["Filtering"] = "btn-danger";
                // Show how many filters have been applied
                ViewData["numberFilters"] = "(" + numberFilters.ToString()
                    + " Filter" + (numberFilters > 1 ? "s" : "") + " Applied)";
            }
            //Before we sort, see if we have called for a change of filtering or sorting
            if (!String.IsNullOrEmpty(actionButton)) //Form Submitted!
            {
                page = 1;//Reset page to start
                if (sortOptions.Contains(actionButton))//Change of sort is requested
                {
                    if (actionButton == sortField) //Reverse order on same field
                    {
                        sortDirection = sortDirection == "asc" ? "desc" : "asc";
                    }
                    sortField = actionButton;//Sort by the button clicked
                }
            }


            //Now we know which field and direction to sort by
            if (sortField == "Status")
            {
                if (sortDirection == "asc")
                {
                    opportunities = opportunities
                         .OrderByDescending(p => p.OpportunityStatus);
                }
                else
                {
                    opportunities = opportunities
                        .OrderBy(p => p.OpportunityStatus);
                }
            }
            else
            {
                if (sortDirection == "asc")
                {
                    opportunities = opportunities
                        .OrderBy(p => p.OpportunityName)
                       .ThenBy(p => p.OpportunityStatus);
                }

                else
                {
                    opportunities = opportunities
                       .OrderByDescending(p => p.OpportunityName)
                    .ThenBy(p => p.OpportunityStatus);

                }
            }

            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            //Handle Paging
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Opportunity>.CreateAsync(opportunities.AsNoTracking(), page ?? 1, pageSize);


            return View(pagedData);
        }

        // GET: Opportunities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opportunity = await _context.Opportunities
                .Include(o => o.OpportunityStatus)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        // GET: Opportunities/Create
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            // Filter out the "Closed" status when creating a new opportunity
            ViewData["OpportunityStatusID"] = new SelectList(
                _context.OpportunityStatuses.Where(s => s.Status != "Closed"),
                "ID",
                "Status");
            return View();
        }

        // POST: Opportunities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create([Bind("ID,OpportunityName,OpportunityEmail,OpportunityPhone,OpportunityNote,OpportunityStatusID")] Opportunity opportunity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(opportunity);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Opportunity successfully created!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["OpportunityStatusID"] = new SelectList(_context.OpportunityStatuses, "ID", "Status", opportunity.OpportunityStatusID);
            return View(opportunity);
        }

        // GET: Opportunities/Edit/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null)
            {
                return NotFound();
            }
            ViewData["OpportunityStatusID"] = new SelectList(_context.OpportunityStatuses, "ID", "Status", opportunity.OpportunityStatusID);
            return View(opportunity);
        }

        // POST: Opportunities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int id, [Bind("ID,OpportunityName,OpportunityEmail,OpportunityPhone,OpportunityNote,OpportunityStatusID")] Opportunity opportunity)
        {
            if (id != opportunity.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(opportunity);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Opportunity successfully updated!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OpportunityExists(opportunity.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewData["OpportunityStatusID"] = new SelectList(_context.OpportunityStatuses, "ID", "Status", opportunity.OpportunityStatusID);
            return View(opportunity);
        }

        // GET: Opportunities/Delete/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opportunity = await _context.Opportunities
                .Include(o => o.OpportunityStatus)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (opportunity == null)
            {
                return NotFound();
            }

            return View(opportunity);
        }

        // POST: Opportunities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity != null)
            {
                opportunity.IsArchived = true;
                _context.Opportunities.Update(opportunity);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Opportunity successfully archived!";
            return RedirectToAction(nameof(Index));
        }

        //Created by Sandip Acharya
        // GET: Opportunities/Archived
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Archived()
        {
            var archivedOpportunitie = await _context.Opportunities
                .Where(c => c.IsArchived)
                .Include(c => c.OpportunityStatus)
                .ToListAsync();
            return View(archivedOpportunitie);
        }

        //Created by Sandip Acharya
        //Recover
        // GET: Opportunities/Recover/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Recover(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opportunitie = await _context.Opportunities
                .Include(c => c.OpportunityStatus)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (opportunitie == null)
            {
                return NotFound();
            }

            return View(opportunitie);
        }

        //Created by Sandip Acharya
        //Recover Opportunities
        // POST: Opportunitie/Recover/5 
        [HttpPost, ActionName("Recover")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RecoverConfirmed(int id)
        {
            var opportunity = await _context.Opportunities
                .Include(o => o.OpportunityStatus) // Include the status to check its value
                .FirstOrDefaultAsync(o => o.ID == id);

            if (opportunity == null)
            {
                return NotFound();
            }

            // Set IsArchived to false
            opportunity.IsArchived = false;

            // Check if the status is "Closed" and change it to "New"
            if (opportunity.OpportunityStatus?.Status == "Closed")
            {
                // Find the ID of the "New" status
                var newStatusId = await _context.OpportunityStatuses
                    .Where(s => s.Status == "New")
                    .Select(s => s.ID)
                    .FirstOrDefaultAsync();

                // Set the status to "New"
                opportunity.OpportunityStatusID = newStatusId;
            }

            // Update the opportunity
            _context.Opportunities.Update(opportunity);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Opportunity successfully recovered.";
            return RedirectToAction(nameof(Index));
        }

        //opportunities count
        [HttpGet]
        public JsonResult GetOpportunityCount()
        {
            int activeCount = _context.Opportunities.Count(o => !o.IsArchived);

            return Json(new { active = activeCount });
        }

        [HttpPost]
        public async Task<IActionResult> AddStatus(string status)
        {
            if (string.IsNullOrEmpty(status))
            {
                return Json(new { success = false, message = "Status is required." });
            }

            // Check if status already exists
            bool exists = await _context.OpportunityStatuses.AnyAsync(s => s.Status == status);
            if (exists)
            {
                return Json(new { success = false, message = "This status already exists." });
            }

            // Create new status
            var opportunityStatus = new OpportunityStatus { Status = status };
            _context.OpportunityStatuses.Add(opportunityStatus);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Status added successfully.",
                id = opportunityStatus.ID,
                text = opportunityStatus.Status
            });
        }


        // Download opportunites 
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Download(string? SearchString, int? OpportunityStatusID, string? selectedColumns)
        {
            var opportunities = _context.Opportunities
                .Include(o => o.OpportunityStatus)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                opportunities = opportunities.Where(o =>
                    o.OpportunityName.Contains(SearchString) ||
                    o.OpportunityEmail.Contains(SearchString) ||
                    o.OpportunityPhone.Contains(SearchString));
            }

            if (OpportunityStatusID.HasValue)
            {
                opportunities = opportunities.Where(o => o.OpportunityStatusID == OpportunityStatusID);
            }

            // Define all available properties with their display names
            var availableProperties = new Dictionary<string, Func<Opportunity, object>>
            {
                { "Name", o => o.OpportunityName },
                { "Email Address", o => o.OpportunityEmail ?? "N/A" },
                { "Phone Number", o => o.OpportunityPhone ?? "N/A" },
                { "Phone Formatted", o => o.PhoneFormat },
                { "Status", o => o.OpportunityStatus?.Status ?? "Unknown" },
                { "Notes", o => o.OpportunityNote ?? "None" },
                { "Archived", o => o.IsArchived ? "Yes" : "No" }
            };

            // Log the selected columns and available properties for debugging
            System.Diagnostics.Debug.WriteLine($"Selected columns: {selectedColumns}");
            System.Diagnostics.Debug.WriteLine($"Available properties: {string.Join(", ", availableProperties.Keys)}");

            // If no columns selected, use all columns
            List<string> columnsToInclude;
            if (string.IsNullOrEmpty(selectedColumns))
            {
                columnsToInclude = availableProperties.Keys.ToList();
                System.Diagnostics.Debug.WriteLine("No columns selected, using all columns");
            }
            else
            {
                columnsToInclude = selectedColumns.Split(',').ToList();
                // Make sure columns exist in our available properties
                var validColumns = columnsToInclude.Where(c => availableProperties.ContainsKey(c)).ToList();
                var invalidColumns = columnsToInclude.Where(c => !availableProperties.ContainsKey(c)).ToList();
                
                if (invalidColumns.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"WARNING: Invalid columns specified: {string.Join(", ", invalidColumns)}");
                }
                
                columnsToInclude = validColumns;
                
                // If somehow no valid columns were selected, use all
                if (columnsToInclude.Count == 0)
                {
                    columnsToInclude = availableProperties.Keys.ToList();
                    System.Diagnostics.Debug.WriteLine("No valid columns selected, using all columns");
                }
            }

            System.Diagnostics.Debug.WriteLine($"Columns to include: {string.Join(", ", columnsToInclude)}");

            // Create a projection based on selected columns
            var filtered = opportunities.ToList().Select(o => {
                var opportunityDto = new Dictionary<string, object>();
                foreach (var column in columnsToInclude)
                {
                    if (availableProperties.ContainsKey(column))
                    {
                        opportunityDto[column] = availableProperties[column](o);
                    }
                }
                return opportunityDto;
            }).ToList();

            if (filtered.Count == 0)
            {
                return NotFound("No opportunities match the selected filters.");
            }

            using (var excel = new ExcelPackage())
            {
                var ws = excel.Workbook.Worksheets.Add("Filtered Opportunities");

                // Add headers
                for (int i = 0; i < columnsToInclude.Count; i++)
                {
                    ws.Cells[3, i + 1].Value = columnsToInclude[i];
                }

                // Style headers
                using (var header = ws.Cells[3, 1, 3, columnsToInclude.Count])
                {
                    header.Style.Font.Bold = true;
                    header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    header.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                }

                // Add data
                int row = 4;
                foreach (var opportunity in filtered)
                {
                    for (int i = 0; i < columnsToInclude.Count; i++)
                    {
                        ws.Cells[row, i + 1].Value = opportunity[columnsToInclude[i]]?.ToString();
                    }
                    row++;
                }

                ws.Cells.AutoFitColumns();
                ws.Cells[1, 1].Value = "Filtered Opportunity Report";

                using (var title = ws.Cells[1, 1, 1, columnsToInclude.Count])
                {
                    title.Merge = true;
                    title.Style.Font.Size = 18;
                    title.Style.Font.Bold = true;
                    title.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));
                ws.Cells[2, columnsToInclude.Count].Value = "Generated: " + now.ToString("yyyy-MM-dd HH:mm");
                ws.Cells[2, columnsToInclude.Count].Style.Font.Size = 12;
                ws.Cells[2, columnsToInclude.Count].Style.Font.Bold = true;
                ws.Cells[2, columnsToInclude.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                return File(excel.GetAsByteArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "FilteredOpportunities.xlsx");
            }
        }
        private void PopulateDropDownLists()
        {
            // Fetch the list of opportunity statuses from the database
            var opportunityStatuses = _context.OpportunityStatuses
                .Where(os => os.Status != "Closed")  // Filter out the "Closed" status
                .OrderBy(os => os.Status)
                .ToList();

            // Create a SelectList with the statuses
            var statusList = new SelectList(opportunityStatuses, "ID", "Status");

            // Create a list to hold all options including "Archived"
            var selectListItems = statusList.ToList();

            // Add a special option for "Archived" with a value that doesn't conflict with existing IDs
            selectListItems.Add(new SelectListItem { Text = "Archived", Value = "-1" });

            // Add the modified list to the ViewBag
            ViewBag.OpportunityStatusID = new SelectList(selectListItems, "Value", "Text");
        }
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> InsertFromExcel(IFormFile theExcel)
        {
            if (theExcel == null || theExcel.Length == 0)
            {
                TempData["Feedback"] = "❌ Error: No file uploaded or file is empty.";
                return RedirectToAction("Index");
            }

            if (!(theExcel.ContentType.Contains("excel") || theExcel.ContentType.Contains("spreadsheet")))
            {
                TempData["Feedback"] = "❌ Error: That file is not a valid Excel spreadsheet.";
                return RedirectToAction("Index");
            }

            using var memoryStream = new MemoryStream();
            await theExcel.CopyToAsync(memoryStream);

            using var package = new ExcelPackage(memoryStream);
            var workSheet = package.Workbook.Worksheets[0];

            int headerRow = 3;
            int dataStartRow = headerRow + 1;

            int imported = 0;
            int skipped = 0;

            // ✅ Check for 'Company' as first column
            var firstHeader = workSheet.Cells[headerRow, 1].Text?.Trim();
            if (!string.Equals(firstHeader, "Name", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Feedback"] = $"❌ Error: First column heading must be <b>Name</b>. (Found: '{firstHeader}')";
                return RedirectToAction("Index");
            }

            for (int row = dataStartRow; row <= workSheet.Dimension.End.Row; row++)
            {
                try
                {
                    string name = workSheet.Cells[row, 1].Text?.Trim();   // Company
                    string email = workSheet.Cells[row, 2].Text?.Trim();  // Email
                    string phone = workSheet.Cells[row, 3].Text?.Trim()?.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                    string note = workSheet.Cells[row, 4].Text?.Trim();   // Notes
                    string statusText = workSheet.Cells[row, 5].Text?.Trim(); // Status (must match DB)

                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(statusText))
                    {
                        skipped++;
                        continue;
                    }

                    // ✅ Skip duplicate
                    bool exists = _context.Opportunities
                        .AsNoTracking()
                        .Any(o => o.OpportunityName.ToLower() == name.ToLower() &&
                                  o.OpportunityEmail.ToLower() == email.ToLower());

                    if (exists)
                    {
                        skipped++;
                        continue;
                    }

                    // ✅ Get status ID
                    var status = _context.OpportunityStatuses
                        .FirstOrDefault(s => s.Status.ToLower() == statusText.ToLower());

                    if (status == null)
                    {
                        skipped++;
                        continue;
                    }

                    var opportunity = new Opportunity
                    {
                        OpportunityName = name,
                        OpportunityEmail = email,
                        OpportunityPhone = phone,
                        OpportunityNote = note,
                        OpportunityStatusID = status.ID
                    };

                    _context.Opportunities.Add(opportunity);
                    imported++;
                }
                catch
                {
                    skipped++;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Feedback"] = $"✅ Imported {imported} new opportunity(ies). ❌ Skipped {skipped} due to duplicates or errors.";
            return RedirectToAction("Index");
        }

        private int GetOpportunityStatusId(string? statusText)
        {
            if (string.IsNullOrWhiteSpace(statusText))
                return _context.OpportunityStatuses.First().ID;

            statusText = statusText.Trim();
            var status = _context.OpportunityStatuses.FirstOrDefault(s => s.Status == statusText);

            if (status != null) return status.ID;

            var newStatus = new OpportunityStatus { Status = statusText };
            _context.OpportunityStatuses.Add(newStatus);
            _context.SaveChanges();
            return newStatus.ID;
        }

        private bool OpportunityExists(int id)
        {
            return _context.Opportunities.Any(e => e.ID == id);
        }
    }
}
