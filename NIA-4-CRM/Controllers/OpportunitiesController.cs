using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using NIA_4_CRM.Utilities;
using NIA_4_CRM.CustomControllers;

namespace NIA_4_CRM.Controllers
{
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
            string[] sortOptions = new[] { "Name", "Status"};
            // Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            // Then in each "test" for filtering, add to the count of Filters applied

            PopulateDropDownLists(); // Data for Foreign Key Filter DDLs

            // Start with Includes to ensure related entities are loaded
            var opportunities = _context.Opportunities
                . Where(c => !c.IsArchived)
                .Include(o => o.OpportunityStatus)
                .AsNoTracking();

            // Apply filters based on the provided parameters
            if (OpportunityStatusID.HasValue)
            {
                opportunities = opportunities.Where(o => o.OpportunityStatusID == OpportunityStatusID);
                numberFilters++;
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
                   opportunities=opportunities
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
        public IActionResult Create()
        {
            ViewData["OpportunityStatusID"] = new SelectList(_context.OpportunityStatuses, "ID", "Status");
            return View();
        }

        // POST: Opportunities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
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
        public async Task<IActionResult> RecoverConfirmed(int id)
        {
            var opportunitie = await _context.Opportunities.FindAsync(id);
            if (opportunitie == null)
            {
                return NotFound();
            }

            opportunitie.IsArchived = false;
            _context.Opportunities.Update(opportunitie);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Opportunities successfully recovered.";
            return RedirectToAction(nameof(Index));
        }

        // Download opportunites 
        public IActionResult Download()
        {
            // Fetch opportunities from the database
            var opportunities = _context.Opportunities
                .Select(o => new
                {
                    Name = o.OpportunityName,
                    Status = o.OpportunityStatusID,
                    Email = o.OpportunityEmail,
                    Phone = o.OpportunityPhone,
                    Note = o.OpportunityNote
                })
                .ToList();

            if (opportunities.Count == 0)
            {
                return NotFound("No opportunities found.");
            }

            using (ExcelPackage excel = new ExcelPackage())
            {
                var workSheet = excel.Workbook.Worksheets.Add("Opportunities");

                // Load data into worksheet
                workSheet.Cells[3, 1].LoadFromCollection(opportunities, true);

                // Style headers
                using (ExcelRange headings = workSheet.Cells[3, 1, 3, 5])
                {
                    headings.Style.Font.Bold = true;
                    headings.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headings.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                }

                // Autofit columns
                workSheet.Cells.AutoFitColumns();

                // Add Title and Timestamp
                workSheet.Cells[1, 1].Value = "Opportunities Report";
                using (ExcelRange Rng = workSheet.Cells[1, 1, 1, 5])
                {
                    Rng.Merge = true;
                    Rng.Style.Font.Bold = true;
                    Rng.Style.Font.Size = 18;
                    Rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                DateTime utcDate = DateTime.UtcNow;
                TimeZoneInfo estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                DateTime localDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, estZone);
                workSheet.Cells[2, 5].Value = "Generated: " + localDate.ToString("yyyy-MM-dd HH:mm");
                workSheet.Cells[2, 5].Style.Font.Size = 12;
                workSheet.Cells[2, 5].Style.Font.Bold = true;
                workSheet.Cells[2, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                // Return Excel File
                Byte[] fileBytes = excel.GetAsByteArray();
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Opportunities.xlsx");
            }
        }

        //Added by sandip acharya to create dropdwon list for filter
        private void PopulateDropDownLists()
        {
            // Fetch the list of opportunity statuses from the database
            var opportunityStatuses = _context.OpportunityStatuses
                .OrderBy(os => os.Status)
                .ToList();

            // Add the list to the ViewBag for use in the view
            ViewBag.OpportunityStatusID = new SelectList(opportunityStatuses, "ID", "Status");
        }
        private bool OpportunityExists(int id)
        {
            return _context.Opportunities.Any(e => e.ID == id);
        }
    }
}
