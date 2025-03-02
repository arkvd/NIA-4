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

namespace NIA_4_CRM.Controllers
{
    public class OpportunitiesController : Controller
    {
        private readonly CrmContext _context;

        public OpportunitiesController(CrmContext context)
        {
            _context = context;
        }

        // GET: Opportunities
        public async Task<IActionResult> Index()
        {
            var crmContext = _context.Opportunities.Include(o => o.OpportunityStatus);
            return View(await crmContext.ToListAsync());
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
                return RedirectToAction(nameof(Index));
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
                _context.Opportunities.Remove(opportunity);
            }

            await _context.SaveChangesAsync();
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

        private bool OpportunityExists(int id)
        {
            return _context.Opportunities.Any(e => e.ID == id);
        }
    }
}
