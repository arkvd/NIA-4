using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using NIA_4_CRM.Utilities;

namespace NIA_4_CRM.Controllers
{
    public class MemberController : Controller
    {
        private readonly CrmContext _context;

        public MemberController(CrmContext context)
        {
            _context = context;
        }

        // GET: Member
        public async Task<IActionResult> Index(string? MemberCity, int? MembershipID, int? page,
            string? actionButton, string sortDirection = "asc", string sortField = "Member Name")
        {
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "Member Name", "Join Date", "City" };

            //Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            //Then in each "test" for filtering, add to the count of Filters applied
            //Filter is Created by Sandip Acharya
            // Data for City and Membership Filter Dropdown List
            PopulateDropDownLists();

            // Start with Includes but make sure your expression returns an
            // IQueryable<Member> so we can add filter and sort options later.
            var members = from m in _context.Members
                          .Where(c => !c.IsArchived) // added by sandip to remove archived members from list
                          .Include(m => m.Membership)
                          .AsNoTracking()
                          select m;

            // Add filters as needed
            if (!string.IsNullOrEmpty(MemberCity))
            {
                members = members.Where(m => m.MemberCity == MemberCity);
            }
            if (MembershipID.HasValue)
            {
                members = members.Where(m => m.MembershipID == MembershipID);
            }
            //Before we sort, see if we have called for a change of filtering or sorting
            if (!String.IsNullOrEmpty(actionButton)) //Form Submitted!
            { 
                page =1;// Reset the page back to start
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
            if (sortField == "Join Date")
            {
                if (sortDirection == "asc")
                {
                     members=members
                    .OrderByDescending(p => p.MemberJoinDate);
                }
                else
                {
                         members= members
                        .OrderBy(p => p.MemberJoinDate);
                }
            }
            else if (sortField == "City")
            {
                if (sortDirection == "asc")
                {
                        members = members
                        .OrderBy(p => p.MemberCity)
                        .ThenBy(p => p.MemberName)
                        .ThenBy(p => p.MemberJoinDate);
                }
                else
                {
                    members = members
                         .OrderByDescending(p => p.MemberCity)
                        .ThenBy(p => p.MemberName)
                        .ThenBy(p => p.MemberJoinDate);
                }
            }
            
            else //Sorting by Patient Name
            {
                if (sortDirection == "asc")
                {
                    members = members
                       .OrderBy(p => p.MemberName);
                        
                }
                else
                {
                    members = members
                       .OrderByDescending(p => p.MemberName);
                       
                }
            }
            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            //Handle Paging
            int pageSize = 10;//Change as required
            var pagedData = await PaginatedList<Member>.CreateAsync(members.AsNoTracking(), page ?? 1, pageSize);

            return View(pagedData);
        }

        // GET: Member/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
                .Include(m => m.Membership)
                .Include(m => m.MemberContacts)
                    .ThenInclude(mc => mc.Contact)
                        .ThenInclude(mc => mc.ContactEmailType)
				.Include(mn => mn.MemberNAICSCodes)
                    .ThenInclude(mn => mn.NAICSCode)
				.FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        // GET: Member/Create
        public IActionResult Create()
        {
            ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType");
            return View();
        }

        // POST: Member/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,MemberName,MemberJoinDate,MemberSize,MemberLogo,MemberWebsite,MemberCity,MemberStreet,MemberPostalCode,MemberNote,MembershipID")] Member member)
        {
            if (ModelState.IsValid)
            {
                _context.Add(member);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType", member.MembershipID);
            return View(member);
        }

        // GET: Member/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType", member.MembershipID);
            return View(member);
        }

        // POST: Member/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,MemberName,MemberJoinDate,MemberSize,MemberLogo,MemberWebsite,MemberCity,MemberStreet,MemberPostalCode,MemberNote,MembershipID")] Member member)
        {
            if (id != member.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(member);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MemberExists(member.ID))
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
            ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType", member.MembershipID);
            return View(member);
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
                .Include(m => m.Membership)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        //Added by Sandip Acharya
        //Converted to Archived
        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member != null)
            {
                member.IsArchived = true;  // Change to remove to archive 
                _context.Members.Update(member);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //Added by Sandip Acharya
        // GET: Member/Archived
        public async Task<IActionResult> Archived()
        {
            var archivedMembers = await _context.Members
                .Where(m => m.IsArchived)
                .Include(m => m.Membership)
                .ToListAsync();
            return View(archivedMembers);
        }

        //Added by Sandip Acharya
        // GET: Member/Recover/5
        public async Task<IActionResult> Recover(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
                .Include(m => m.Membership)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        //Added by Sandip Acharya
        // POST: Member/Recover/5
        [HttpPost, ActionName("Recover")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecoverConfirmed(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            member.IsArchived = false;
            _context.Members.Update(member);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Member successfully recovered.";
            return RedirectToAction(nameof(Index));
        }

        //PopulateDropDownLists is created by Sandip
        private void PopulateDropDownLists(string? selectedCity = null, int? selectedMembershipID = null)
        {
            var cities = _context.Members
                .Select(m => m.MemberCity)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.MemberCity = new SelectList(cities, selectedCity);

            var memberships = _context.Memberships
                .OrderBy(m => m.MembershipType)
                .ToList();

            ViewBag.MembershipID = new SelectList(memberships, "ID", "MembershipType", selectedMembershipID);
        }
        private bool MemberExists(int id)
        {
            return _context.Members.Any(e => e.ID == id);
        }
    }
}
