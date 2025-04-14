using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using NIA_4_CRM.CustomControllers;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using NIA_4_CRM.Utilities;
using NIA_4_CRM.ViewModels;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace NIA_4_CRM.Controllers
{
    [Authorize]
    public class MemberController : CognizantController
    {
        private readonly CrmContext _context;

        public MemberController(CrmContext context)
        {
            _context = context;
        }

        // GET: Member
        public async Task<IActionResult> Index(string? MemberCity, string? SearchString, int? MembershipID, int? page, int? pageSizeID,
            string? actionButton, string sortDirection = "asc", string sortField = "Member Name")
        {
            // Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "Member Name", "Join Date", "City" };
            //Filter is Created by Sandip Acharya
            // Data for City and Membership Filter Dropdown List
            PopulateDropDownLists();

            // Start with Includes but make sure your expression returns an
            // IQueryable<Member> so we can add filter and sort options later.
            var members = from m in _context.Members
                    .Include(mn => mn.MemberMemberships)
                        .ThenInclude(mn => mn.Membership)
                          .Where(c => !c.IsArchived) // added by sandip to remove archived members from list
                          .AsNoTracking()
                          select m;

            // Add filters as needed
            if (!string.IsNullOrEmpty(MemberCity))
            {
                members = members.Where(m => m.MemberCity == MemberCity);
                numberFilters++;
            }
            if (MembershipID.HasValue)
            {
                members = members.Where(m => m.MemberMemberships.Any(mm => mm.MembershipID == MembershipID));
                numberFilters++;
            }
            if (!String.IsNullOrEmpty(SearchString))
            {
                members = members.Where(o => o.MemberName.ToUpper().Contains(SearchString.ToUpper()));
                numberFilters++;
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
            if (sortField == "Join Date")
            {
                if (sortDirection == "asc")
                {
                    members = members
                   .OrderByDescending(p => p.MemberJoinDate);
                }
                else
                {
                    members = members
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

            else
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
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Member>.CreateAsync(members.AsNoTracking(), page ?? 1, pageSize);

            // Give feedback about the state of the filters
            if (numberFilters != 0)
            {
                // Toggle the Open/Closed state of the collapse depending on if we are filtering
                ViewData["Filtering"] = "btn-danger";
                // Show how many filters have been applied
                ViewData["numberFilters"] = "(" + numberFilters.ToString()
                    + " Filter" + (numberFilters > 1 ? "s" : "") + " Applied)";
            }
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
                .Include(m => m.MemberContacts)
                    .ThenInclude(mc => mc.Contact)
                        .ThenInclude(mc => mc.ContactEmailType)
                .Include(mn => mn.MemberNAICSCodes)
                    .ThenInclude(mn => mn.NAICSCode)
                .Include(mn => mn.MemberMemberships)
                    .ThenInclude(mn => mn.Membership)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }

            return View(member);
        }

        // GET: Member/Create
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            Member member = new Member();
            PopulateAssignedContactData(member);
            PopulateAssignedNAICSCODEData(member);
            PopulateAssignedMembershipData(member);

            // Ensure dropdowns are populated if the partial is rendered separately
            ViewBag.ContactEmailTypeID = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName");
            ViewBag.Departments = new SelectList(_context.Contacts
                .Where(c => !string.IsNullOrEmpty(c.ContactDepartment))
                .Select(c => c.ContactDepartment)
                .Distinct()
                .OrderBy(d => d));

            return View(member);
        }

        // POST: Member/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,MemberName,MemberJoinDate,MemberSize,MemberLogo,MemberWebsite,MemberCity,Province,MemberStreet,MemberPostalCode,MemberNote")] Member member,
            string[] selectedOptions, string[] selectedNAICSOptions, string[] selectedMembershipOptions)
        {
            try
            {
                UpdateMemberContacts(selectedOptions, member);
                UpdateMemberNAICSCode(selectedNAICSOptions, member);
                //UpdateMemberMembership(selectedMembershipOptions, member);

                //Add the selected Membership
                if (selectedMembershipOptions != null)
                {
                    foreach (var Membership in selectedMembershipOptions)
                    {
                        var MembershipToAdd = new MemberMembership { MemberID = member.ID, MembershipID = int.Parse(Membership) };
                        member.MemberMemberships.Add(MembershipToAdd);
                    }
                }

                // CLEAR OLD ERRORS FOR DYNAMIC VALIDATION BEFORE RECHECKING
                ModelState.Clear();
                TryValidateModel(member); // Revalidate after updating data

                if (ModelState.IsValid)
                {
                    _context.Add(member);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Member successfully created!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (RetryLimitExceededException /* dex */)//This is a Transaction in the Database!
            {
                ModelState.AddModelError("", "Unable to save changes after multiple attempts. " +
                    "Try again, and if the problem persists, see your system administrator.");
            }
            catch (DbUpdateException dex)
            {
                ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
            }

            //ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType");

            PopulateAssignedContactData(member);
            PopulateAssignedNAICSCODEData(member);
            PopulateAssignedMembershipData(member);
            return View(member);
        }

        // GET: Member/Edit/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
                .Include(m => m.MemberContacts)
                    .ThenInclude(mc => mc.Contact)
                .Include(m => m.MemberNAICSCodes)
                    .ThenInclude(m => m.NAICSCode)
                .Include(m => m.MemberMemberships)
                    .ThenInclude(m => m.Membership)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (member == null)
            {
                return NotFound();
            }
            //ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType");
            PopulateAssignedContactData(member);
            PopulateAssignedNAICSCODEData(member);
            PopulateAssignedMembershipData(member);

            // Populate for partial view
            ViewBag.ContactEmailTypeID = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName");
            ViewBag.Departments = new SelectList(_context.Contacts
                .Where(c => !string.IsNullOrEmpty(c.ContactDepartment))
                .Select(c => c.ContactDepartment)
                .Distinct()
                .OrderBy(d => d));

            return View(member);
        }

        // POST: Member/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int id, string[] selectedOptions, string[] selectedNAICSOptions, string[] selectedMemberships)
        {
            //Go get the Member to update
            var memberToUpdate = await _context.Members
                 .Include(m => m.MemberContacts)
                    .ThenInclude(mc => mc.Contact)
                .Include(m => m.MemberNAICSCodes)
                    .ThenInclude(m => m.NAICSCode)
                .Include(m => m.MemberMemberships)
                    .ThenInclude(m => m.Membership)
                .FirstOrDefaultAsync(p => p.ID == id);

            //Check that you got it or exit with a not found error
            if (id != memberToUpdate.ID)
            {
                return NotFound();
            }

            //update the member contact
            UpdateMemberContacts(selectedOptions, memberToUpdate);
            //update the member NAICSCode
            UpdateMemberNAICSCode(selectedNAICSOptions, memberToUpdate);
            //update the member Membership
            UpdateMemberMembership(selectedMemberships, memberToUpdate);




            //Try updating it with the values posted
            if (await TryUpdateModelAsync<Member>(memberToUpdate, "",
                p => p.MemberName, p => p.MemberJoinDate, p => p.MemberSize, p => p.MemberLogo, p => p.MemberWebsite,
                p => p.MemberCity, p => p.Province, p => p.MemberStreet, p => p.MemberPostalCode, p => p.MemberNote))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Member successfully updated!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MemberExists(memberToUpdate.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException dex)
                {
                    if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed: Members.MemberPostalCode"))
                    {
                        ModelState.AddModelError("MemberPostalCode", "Unable to save changes. Remember, " +
                            "you cannot have duplicate MemberPostalCode numbers.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    }
                }
            }
            //ViewData["MembershipID"] = new SelectList(_context.Memberships, "ID", "MembershipType");
            PopulateAssignedContactData(memberToUpdate);
            PopulateAssignedNAICSCODEData(memberToUpdate);
            PopulateAssignedMembershipData(memberToUpdate);
            return View(memberToUpdate);
        }

        // GET: Member/Delete/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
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
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteConfirmed(int id, string CancellationReason, DateTime CancellationDate)
        {
            var member = await _context.Members
                .Include(m => m.CancelledMembers)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (member == null)
            {
                return NotFound();
            }

            var cancelledMember = new CancelledMember
            {
                MemberID = member.ID,
                CancellationReason = CancellationReason,
                CancellationDate = CancellationDate // This comes from Delete.cshtml, defaulting to DateTime.Now
            };

            member.IsArchived = true;
            member.CancelledMembers.Add(cancelledMember);
            _context.Members.Update(member);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Member successfully archived with cancellation details!";
            return RedirectToAction(nameof(Index));
        }
        //Added by Sandip Acharya
        // GET: Member/Archived
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Archived()
        {
            var archivedMembers = await _context.Members
                .Where(m => m.IsArchived)
                .Include(mn => mn.MemberMemberships)
                    .ThenInclude(mn => mn.Membership)
                .ToListAsync();
            return View(archivedMembers);
        }
        //Added by Sandip Acharya
        // GET: Member/Recover/5
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Recover(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Members
                .Include(m => m.MemberMemberships)
                    .ThenInclude(m => m.Membership)
                .Include(m => m.CancelledMembers) // Added to load cancellation details
                .FirstOrDefaultAsync(m => m.ID == id);

            if (member == null)
            {
                return NotFound();
            }

            // Optional: Debugging to confirm data is loaded
            System.Diagnostics.Debug.WriteLine($"Member ID: {member.ID}, CancelledMembers Count: {member.CancelledMembers.Count}");
            foreach (var cm in member.CancelledMembers)
            {
                System.Diagnostics.Debug.WriteLine($"Cancellation Reason: {cm.CancellationReason}, Date: {cm.CancellationDate}");
            }

            return View(member);
        }

        //Added by Sandip Acharya
        // POST: Member/Recover/5
        [HttpPost, ActionName("Recover")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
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


        [HttpGet]
        public JsonResult GetMemberCount()
        {
            int count = _context.Members.Count(m => !m.IsArchived);
            return Json(new { memberCount = count });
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


        //updates Population M:M Method
        private void PopulateAssignedContactData(Member member)
        {
            //For this to work, you must have Included the child collection in the parent object
            var allOptions = _context.Contacts;
            var currentOptionsHS = new HashSet<int>(member.MemberContacts.Select(b => b.ContactID));
            //Instead of one list with a boolean, we will make two lists
            var selected = new List<ListOptionVM>();
            var available = new List<ListOptionVM>();
            foreach (var s in allOptions)
            {
                if (currentOptionsHS.Contains(s.ID))
                {
                    selected.Add(new ListOptionVM
                    {
                        ID = s.ID,
                        DisplayText = s.FullFormalName
                    });
                }
                else
                {
                    available.Add(new ListOptionVM
                    {
                        ID = s.ID,
                        DisplayText = s.FullFormalName
                    });
                }
            }

            ViewData["selOpts"] = new MultiSelectList(selected.OrderBy(s => s.DisplayText), "ID", "DisplayText");
            ViewData["availOpts"] = new MultiSelectList(available.OrderBy(s => s.DisplayText), "ID", "DisplayText");
        }



        private void PopulateAssignedNAICSCODEData(Member member)
        {
            //For this to work, you must have Included the child collection in the parent object
            var allOptions = _context.NAICSCodes;
            var currentOptionsHS = new HashSet<int>(member.MemberNAICSCodes.Select(b => b.NAICScodeID));
            //Instead of one list with a boolean, we will make two lists
            var selected = new List<ListOptionVM>();
            var available = new List<ListOptionVM>();
            foreach (var s in allOptions)
            {
                if (currentOptionsHS.Contains(s.ID))
                {
                    selected.Add(new ListOptionVM
                    {
                        ID = s.ID,
                        DisplayText = s.FullNAICSCode
                    });
                }
                else
                {
                    available.Add(new ListOptionVM
                    {
                        ID = s.ID,
                        DisplayText = s.FullNAICSCode
                    });
                }
            }

            ViewData["selNAICSOpts"] = new MultiSelectList(selected.OrderBy(s => s.DisplayText), "ID", "DisplayText");
            ViewData["availNAICSOpts"] = new MultiSelectList(available.OrderBy(s => s.DisplayText), "ID", "DisplayText");
        }

        private void PopulateAssignedMembershipData(Member member)
        {
            //For this to work, you must have Included the MemberMembership 
            //in the Member
            var allOptions = _context.Memberships;
            var currentOptionIDs = new HashSet<int>(member.MemberMemberships.Select(b => b.MembershipID));
            var checkBoxes = new List<CheckOptionVM>();
            foreach (var option in allOptions)
            {
                checkBoxes.Add(new CheckOptionVM
                {
                    ID = option.ID,
                    DisplayText = option.MembershipType,
                    Assigned = currentOptionIDs.Contains(option.ID)
                });
            }
            ViewData["MembershipOptions"] = checkBoxes;
        }


        //Download the members list 

        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Download(string? SearchString, string? MemberCity, string? MembershipType, string? selectedColumns)
        {
            var members = _context.Members
                .Include(m => m.MemberMemberships)
                .ThenInclude(mm => mm.Membership)
                .Include(m => m.MemberContacts)
                .ThenInclude(mc => mc.Contact)
                .Include(m => m.MemberNAICSCodes)
                .ThenInclude(mnc => mnc.NAICSCode)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchString))
                members = members.Where(m => m.MemberName.Contains(SearchString));

            if (!string.IsNullOrWhiteSpace(MemberCity))
                members = members.Where(m => m.MemberCity == MemberCity);

            if (!string.IsNullOrWhiteSpace(MembershipType))
                members = members.Where(m => m.MemberMemberships.Any(mm => mm.Membership.MembershipType == MembershipType));

            // Define all available properties with their display names
            var availableProperties = new Dictionary<string, Func<Member, object>>
            {
                { "Member Name", m => m.MemberName },
                { "Join Date", m => m.MemberJoinDate.ToString("yyyy-MM-dd") },
                { "Size", m => m.MemberSize },
                { "Website", m => m.MemberWebsite },
                { "Street", m => m.MemberStreet },
                { "City", m => m.MemberCity },
                { "Province", m => m.Province },
                { "Postal Code", m => m.MemberPostalCode },
                { "Notes", m => m.MemberNote },
                { "Contacts", m => string.Join(", ", m.MemberContacts.Select(mc => mc.Contact.FullFormalName)) },
                { "NAICS Codes", m => string.Join(", ", m.MemberNAICSCodes.Select(mnc => mnc.NAICSCode.FullNAICSCode)) },
                { "Membership Type", m => string.Join(", ", m.MemberMemberships.Select(mm => mm.Membership.MembershipType)) },
                { "Archived", m => m.IsArchived ? "Yes" : "No" }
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
            var filtered = members.ToList().Select(m =>
            {
                var memberDto = new Dictionary<string, object>();
                foreach (var column in columnsToInclude)
                {
                    if (availableProperties.ContainsKey(column))
                    {
                        memberDto[column] = availableProperties[column](m);
                    }
                }
                return memberDto;
            }).ToList();

            if (filtered.Count == 0)
                return NotFound("No members found with the applied filters.");

            using (var excel = new ExcelPackage())
            {
                var ws = excel.Workbook.Worksheets.Add("Filtered Members");

                // Add headers
                for (int i = 0; i < columnsToInclude.Count; i++)
                {
                    ws.Cells[3, i + 1].Value = columnsToInclude[i];
                }

                // Style headers
                using (var headings = ws.Cells[3, 1, 3, columnsToInclude.Count])
                {
                    headings.Style.Font.Bold = true;
                    headings.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headings.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                }

                // Add data
                int row = 4;
                foreach (var member in filtered)
                {
                    for (int i = 0; i < columnsToInclude.Count; i++)
                    {
                        ws.Cells[row, i + 1].Value = member[columnsToInclude[i]]?.ToString();

                        // Apply date formatting if this is the Join Date column
                        if (columnsToInclude[i] == "Join Date")
                        {
                            ws.Cells[row, i + 1].Style.Numberformat.Format = "yyyy-mm-dd";
                        }

                        // Apply number formatting if this is the Size column
                        if (columnsToInclude[i] == "Size")
                        {
                            ws.Cells[row, i + 1].Style.Numberformat.Format = "#,##0";
                        }
                    }
                    row++;
                }

                ws.Cells.AutoFitColumns();
                ws.Cells[1, 1].Value = "NIA Filtered Members Report";
                using (var rng = ws.Cells[1, 1, 1, columnsToInclude.Count])
                {
                    rng.Merge = true;
                    rng.Style.Font.Bold = true;
                    rng.Style.Font.Size = 18;
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));
                ws.Cells[2, columnsToInclude.Count].Value = "Generated: " + now.ToString("yyyy-MM-dd HH:mm");
                ws.Cells[2, columnsToInclude.Count].Style.Font.Bold = true;
                ws.Cells[2, columnsToInclude.Count].Style.Font.Size = 12;
                ws.Cells[2, columnsToInclude.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                return File(excel.GetAsByteArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "FilteredMembers.xlsx");
            }
        }

        //updates Population M:M Method
        [Authorize(Roles = "Admin,Manager")]
        private void UpdateMemberContacts(string[] selectedOptions, Member memberToUpdate)
        {
            if (selectedOptions == null)
            {
                memberToUpdate.MemberContacts = new List<MemberContact>();
                return;
            }

            var selectedOptionsHS = new HashSet<string>(selectedOptions);
            var currentOptionsHS = new HashSet<int>(memberToUpdate.MemberContacts.Select(b => b.ContactID));
            foreach (var s in _context.Contacts)
            {
                if (selectedOptionsHS.Contains(s.ID.ToString()))//it is selected
                {
                    if (!currentOptionsHS.Contains(s.ID))//but not currently in the Member's collection - Add it!
                    {
                        memberToUpdate.MemberContacts.Add(new MemberContact
                        {
                            ContactID = s.ID,
                            MemberID = memberToUpdate.ID
                        });
                    }
                }
                else //not selected
                {
                    if (currentOptionsHS.Contains(s.ID))//but is currently in the Doctor's collection - Remove it!
                    {
                        MemberContact? specToRemove = memberToUpdate.MemberContacts.FirstOrDefault(d => d.ContactID == s.ID);
                        if (specToRemove != null)
                        {
                            _context.Remove(specToRemove);
                        }
                    }
                }
            }
        }

        [HttpGet]
        public IActionResult CreateContact(int? memberId = null)
        {
            ViewBag.ContactEmailTypeID = new SelectList(
                _context.ContactEmailTypes.OrderBy(t => t.ContactEmailTypeName),
                "ID",
                "ContactEmailTypeName"
            );

            var departments = _context.Contacts
                .Where(c => !string.IsNullOrEmpty(c.ContactDepartment))
                .Select(c => c.ContactDepartment)
                .Distinct()
                .OrderBy(d => d)
                .ToList();
            ViewBag.Departments = new SelectList(departments); // Matches ViewData["Departments"]

            if (memberId.HasValue && memberId != 0)
            {
                ViewBag.MemberId = memberId.Value;
            }

            return PartialView("_ContactCreate", new Contact());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContact([Bind("ContactFirstName,ContactLastName,ContactPhone,ContactEmail,ContactDepartment,ContactEmailTypeID")] Contact contact, int? memberId = null)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contact);
                await _context.SaveChangesAsync();

                if (memberId.HasValue && memberId != 0)
                {
                    var member = await _context.Members.FindAsync(memberId.Value);
                    if (member != null)
                    {
                        member.MemberContacts.Add(new MemberContact { MemberID = memberId.Value, ContactID = contact.ID });
                        await _context.SaveChangesAsync();
                    }
                }

                return Json(new { success = true, message = "Contact created successfully", id = contact.ID, text = $"{contact.ContactFirstName} {contact.ContactLastName}" });
            }
            return Json(new { success = false, message = "Invalid contact data" });
        }


        [HttpPost]
        public async Task<IActionResult> AddDepartment(string department)
        {
            if (string.IsNullOrEmpty(department))
            {
                return Json(new { success = false, message = "Department name is required." });
            }

            // Check if department already exists in any contact
            bool exists = await _context.Contacts.AnyAsync(c => c.ContactDepartment == department);
            if (exists)
            {
                return Json(new { success = false, message = "This department already exists." });
            }

            // No need to create a record since departments are stored as strings directly on Contact objects,
            // but return success response with the department name
            return Json(new
            {
                success = true,
                message = "Department added successfully.",
                text = department
            });
        }

        //added to create a drop[ dwon list for email type in   in member
        private int GetEmailTypeId(string? typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
            {
                // Fallback: Use first available type
                return _context.ContactEmailTypes.First().ID;
            }

            typeName = typeName.Trim();

            var type = _context.ContactEmailTypes.FirstOrDefault(t => t.ContactEmailTypeName == typeName);
            if (type != null)
            {
                return type.ID;
            }

            // Optional: Auto-create a new Email Type if not found
            var newType = new ContactEmailType { ContactEmailTypeName = typeName };
            _context.ContactEmailTypes.Add(newType);
            _context.SaveChanges();
            return newType.ID;
        }


        [HttpPost]
        public async Task<IActionResult> AddMembershipType(string membershipType)
        {
            if (string.IsNullOrEmpty(membershipType))
            {
                return Json(new { success = false, message = "Membership type is required." });
            }

            // Check if membership type already exists
            bool exists = await _context.Memberships.AnyAsync(m => m.MembershipType == membershipType);
            if (exists)
            {
                return Json(new { success = false, message = "This membership type already exists." });
            }

            // Create new membership type
            var membership = new Membership { MembershipType = membershipType };
            _context.Memberships.Add(membership);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Membership type added successfully.",
                id = membership.ID,
                text = membership.MembershipType
            });
        }

        [Authorize(Roles = "Admin,Manager")]
        private void UpdateMemberNAICSCode(string[] selectedOptions, Member memberToUpdate)
        {
            if (selectedOptions == null || selectedOptions.Length == 0)
            {
                memberToUpdate.MemberNAICSCodes = new List<MemberNAICSCode>();
                return;
            }

            var selectedOptionsHS = new HashSet<string>(selectedOptions);
            var currentOptionsHS = new HashSet<int>(memberToUpdate.MemberNAICSCodes.Select(b => b.NAICScodeID));
            foreach (var s in _context.NAICSCodes)
            {
                if (selectedOptionsHS.Contains(s.ID.ToString()))//it is selected
                {
                    if (!currentOptionsHS.Contains(s.ID))//but not currently in the Member's collection - Add it!
                    {
                        memberToUpdate.MemberNAICSCodes.Add(new MemberNAICSCode
                        {
                            NAICScodeID = s.ID,
                            MemberID = memberToUpdate.ID
                        });
                    }
                }
                else //not selected
                {
                    if (currentOptionsHS.Contains(s.ID))//but is currently in the Doctor's collection - Remove it!
                    {
                        MemberNAICSCode? specToRemove = memberToUpdate.MemberNAICSCodes.FirstOrDefault(d => d.NAICScodeID == s.ID);
                        if (specToRemove != null)
                        {
                            _context.Remove(specToRemove);
                        }
                    }
                }
            }
        }

        //edit for MemberMembership
        [Authorize(Roles = "Admin,Manager")]
        private void UpdateMemberMembership(string[] selectedOptions, Member memberToUpdate)
        {
            if (selectedOptions == null || selectedOptions.Length == 0)
            {
                //replace with a new empty collection
                memberToUpdate.MemberMemberships = new List<MemberMembership>();
                return;
            }

            var selectedOptionsHS = new HashSet<string>(selectedOptions);
            var memberOptionsHS = new HashSet<int>
                (memberToUpdate.MemberMemberships.Select(c => c.MembershipID));//IDs of the currently selected Membership
            foreach (var option in _context.Memberships)
            {
                if (selectedOptionsHS.Contains(option.ID.ToString())) //It is checked
                {
                    if (!memberOptionsHS.Contains(option.ID))  //but not currently in the history
                    {
                        memberToUpdate.MemberMemberships.Add(new MemberMembership { MemberID = memberToUpdate.ID, MembershipID = option.ID });
                    }
                }
                else
                {
                    //Checkbox Not checked
                    if (memberOptionsHS.Contains(option.ID)) //but it is currently in the history - so remove it
                    {
                        MemberMembership MembershipToRemove = memberToUpdate
                            .MemberMemberships.SingleOrDefault(c => c.MembershipID == option.ID);
                        _context.Remove(MembershipToRemove);
                    }
                }
            }
        }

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

            int successCount = 0;
            int errorCount = 0;
            int headerRow = 3;

            if (!workSheet.Cells[headerRow, 1].Text.Trim().Equals("Member Name", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Feedback"] = "❌ Error: First column heading must be <b>Member Name</b>.";
                return RedirectToAction("Index");
            }

            for (int row = headerRow + 1; row <= workSheet.Dimension.End.Row; row++)
            {
                if (string.IsNullOrWhiteSpace(workSheet.Cells[row, 1].Text))
                    continue;

                Member member = null;

                try
                {
                    string name = workSheet.Cells[row, 1].Text.Trim();

                    member = _context.Members
                        .Include(m => m.MemberNAICSCodes)
                        .Include(m => m.MemberMemberships)
                        .FirstOrDefault(m => m.MemberName == name);

                    bool isNew = false;

                    if (member == null)
                    {
                        member = new Member
                        {
                            MemberName = name,
                            MemberNAICSCodes = new List<MemberNAICSCode>(),
                            MemberMemberships = new List<MemberMembership>()
                        };
                        isNew = true;
                    }
                    else
                    {
                        member.MemberNAICSCodes.Clear();
                        member.MemberMemberships.Clear();
                    }

                    member.MemberJoinDate = DateTime.TryParse(workSheet.Cells[row, 2].Text, out var joinDate) ? joinDate : DateTime.Now;
                    member.MemberSize = int.TryParse(workSheet.Cells[row, 3].Text, out var size) ? size : 0;
                    member.MemberCity = workSheet.Cells[row, 4].Text;
                    member.MemberPostalCode = workSheet.Cells[row, 5].Text;
                    member.Province = "ON";
                    member.MemberStreet = "Imported";

                    // ✅ Membership types
                    string membershipTypes = workSheet.Cells[row, 6].Text;
                    if (!string.IsNullOrWhiteSpace(membershipTypes))
                    {
                        var types = membershipTypes.Split(',');
                        foreach (var type in types)
                        {
                            string cleaned = type.Trim();
                            if (!string.IsNullOrWhiteSpace(cleaned))
                            {
                                int membershipId = GetMembershipId(cleaned);
                                if (membershipId != 0)
                                {
                                    member.MemberMemberships.Add(new MemberMembership
                                    {
                                        MembershipID = membershipId
                                    });
                                }
                            }
                        }
                    }

                    // ✅ NAICS from column 7
                    string naicsCode = workSheet.Cells[row, 7].Text.Trim();
                    if (!string.IsNullOrWhiteSpace(naicsCode))
                    {
                        int? naicsId = GetNAICScodeId(naicsCode);
                        if (naicsId.HasValue)
                        {
                            member.MemberNAICSCodes.Add(new MemberNAICSCode
                            {
                                NAICScodeID = naicsId.Value
                            });
                        }
                    }

                    if (isNew)
                        _context.Members.Add(member);
                    else
                        _context.Members.Update(member);

                    await _context.SaveChangesAsync();
                    successCount++;
                }
                catch (Exception ex)
                {
                    errorCount++;
                    if (member != null)
                        _context.Entry(member).State = EntityState.Detached;

                    var errorMessage = ex.InnerException?.Message ?? ex.Message;
                    TempData["Feedback"] = $"❌ Error on row {row}: {errorMessage}";
                    break;
                }
            }

            if (successCount == 0 && errorCount > 0 && TempData["Feedback"] == null)
            {
                TempData["Feedback"] = $"❌ Skipped {errorCount} row(s) due to errors. Check the Excel data.";
            }
            else if (TempData["Feedback"] == null)
            {
                TempData["Feedback"] = $"✅ Imported/Updated {successCount} member(s). ❌ Skipped {errorCount} due to errors.";
            }

            return RedirectToAction("Index");
        }


        //Added by Sandip to get member by city to generate a pie chart
        [HttpGet]
        public IActionResult GetMembersByCity()
        {
            var membersByCity = _context.Members
                .Where(m => !m.IsArchived) // Filter out archived members
                .GroupBy(m => m.MemberCity)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .ToList();
            return Json(membersByCity);
        }

        //Added by sandip to get membership type to create bar graph for member by membership type
        [HttpGet]
        public IActionResult GetMembersByMembershipType()
        {
            var membersByMembership = _context.MemberMemberships
                .Join(_context.Members,
                      mm => mm.MemberID,
                      m => m.ID,
                      (mm, m) => new { mm.MembershipID, m.IsArchived })
                .Where(x => !x.IsArchived)
                .Join(_context.Memberships,
                      mm => mm.MembershipID,
                      m => m.ID,
                      (mm, m) => new { MembershipType = m.MembershipType })
                .GroupBy(x => x.MembershipType)
                .Select(g => new { MembershipType = g.Key, Count = g.Count() })
                .ToList();
            return Json(membersByMembership);
        }

        private int GetMembershipId(string? typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return 0;

            var match = _context.Memberships.FirstOrDefault(m => m.MembershipType == typeName.Trim());
            return match?.ID ?? 0;
        }
        private int? GetNAICScodeId(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            var existing = _context.NAICSCodes.FirstOrDefault(n => n.NAICSCodeName == code);
            return existing?.ID;
        }



        private bool MemberExists(int id)
        {
            return _context.Members.Any(e => e.ID == id);
        }
    }
}
