using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.CustomControllers;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;
using NIA_4_CRM.Utilities;
using OfficeOpenXml.Style;
using OfficeOpenXml;

namespace NIA_4_CRM.Controllers
{
    public class ContactController : CognizantController
    {
        private readonly CrmContext _context;

        public ContactController(CrmContext context)
        {
            _context = context;
        }

        // GET: Contact
        public async Task<IActionResult> Index(string? SearchString, string? ContactDepartment, int? ContactEmailTypeID, int? page, int? pageSizeID,
           string? actionButton, string sortDirection = "asc", string sortField = "First Name")
        {

            // Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "First Name", "Last Name", "Department" };
            //Filter is created by Sandip Acharya
            // Data for Department and Email Type Filter DropDown Lists
            PopulateDropDownLists();

            // Start with Includes but make sure your expression returns an
            // IQueryable<Contact> so we can add filter and sort options later.
            var contacts = from c in _context.Contacts
                           .Where(c => !c.IsArchived) // added by sandip to remove archived contacts from list
                           .Include(c => c.ContactEmailType)
                           .Include(c => c.MemberContacts)
                            .ThenInclude(c => c.Member)
                           .AsNoTracking()
                           select c;

            // Add as many filters as needed
            if (!string.IsNullOrEmpty(ContactDepartment))
            {
                contacts = contacts.Where(c => c.ContactDepartment == ContactDepartment);
                numberFilters++;
            }
            if (ContactEmailTypeID.HasValue)
            {
                contacts = contacts.Where(c => c.ContactEmailTypeID == ContactEmailTypeID);
                numberFilters++;
            }
            if (!string.IsNullOrEmpty(SearchString))
            {
                contacts = contacts.Where(c => c.ContactLastName.ToUpper().Contains(SearchString.ToUpper())
                                            || c.ContactFirstName.ToUpper().Contains(SearchString.ToUpper()));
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
            if (sortField == "Department")
            {
                if (sortDirection == "asc")
                {
                    contacts=contacts
                   .OrderByDescending(p => p.ContactDepartment);
                }
                else
                {
                          contacts = contacts
                         .OrderBy(p => p.ContactDepartment);
                }
            }
            else if (sortField == "Last Name")
            {
                if (sortDirection == "asc")
                {
                        contacts = contacts
                        .OrderBy(p => p.ContactLastName)
                        .ThenBy(p => p.ContactFirstName)
                        .ThenBy(p => p.ContactDepartment);
                }
                else
                {
                         contacts = contacts
                        .OrderByDescending(p => p.ContactLastName)
                        .ThenBy(p => p.ContactFirstName)
                        .ThenBy(p => p.ContactDepartment);
                }
            }

            else //Sorting by Patient Name
            {
                if (sortDirection == "asc")
                {
                    contacts = contacts
                        .OrderBy(p => p.ContactFirstName);
                        
                }
                else
                {
                    contacts = contacts
                        .OrderByDescending(p => p.ContactFirstName);
                        
                }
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
            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            //Handle Paging
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID,ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Contact>.CreateAsync(contacts.AsNoTracking(), page ?? 1, pageSize);

            return View(pagedData);
        }
         
        // GET: Contact/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contact = await _context.Contacts
                .Include(c => c.ContactEmailType)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        // GET: Contact/Create
        public IActionResult Create()
        {
            // Populate the department list (example with predefined departments)
            var departments = new[] { "HR", "Sales", "IT", "Finance", "Marketing", "Operations", "Customer Support" };
            ViewData["Departments"] = new SelectList(departments);



            ViewData["ContactEmailTypeID"] = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName");
            return View();
        }

        // POST: Contact/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,ContactFirstName,ContactLastName,ContactPhone,ContactEmail,ContactDepartment,ContactEmailTypeID")] Contact contact)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(contact);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Contact successfully created!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException dex)
            {
                if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed: Contacts.ContactEmail"))
                {
                    ModelState.AddModelError("ContactEmail", "Unable to save changes. Remember, " +
                        "you cannot have duplicate Email address.");
                }
                else
                {
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                }
            }

            // Populate the department list (example with predefined departments)
            var departments = new[] { "HR", "Sales", "IT", "Finance", "Marketing", "Operations", "Customer Support" };
            ViewData["Departments"] = new SelectList(departments);



            ViewData["ContactEmailTypeID"] = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName", contact.ContactEmailTypeID);
            return View(contact);
        }

        // GET: Contact/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            // Re-populate the department list for the dropdown
            var departments = new[] {"HR", "Sales", "IT", "Finance", "Marketing", "Operations", "Customer Support" };
            ViewData["Departments"] = new SelectList(departments, contact.ContactDepartment);

            ViewData["ContactEmailTypeID"] = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName", contact.ContactEmailTypeID);
            return View(contact);
        }

        // POST: Contact/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id)
        {
            //Go get the contact to update
            var contactToUpdate = await _context.Contacts.FirstOrDefaultAsync(p => p.ID == id);

            if (contactToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Contact>(contactToUpdate, "",
                p => p.ContactFirstName, p => p.ContactLastName, p => p.ContactPhone, p => p.ContactEmail, p => p.ContactDepartment,
                p => p.ContactEmailTypeID))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Contact successfully updated!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactExists(contactToUpdate.ID))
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
                    if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed: Contacts.ContactEmail"))
                    {
                        ModelState.AddModelError("ContactEmail", "Unable to save changes. Remember, " +
                            "you cannot have duplicate Email address.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists see your system administrator.");
                    }
                }
            }

            // Re-populate the department list for the dropdown
            var departments = new[] {"HR", "Sales", "IT", "Finance", "Marketing", "Operations", "Customer Support" };
            ViewData["Departments"] = new SelectList(departments, contactToUpdate.ContactDepartment);


            ViewData["ContactEmailTypeID"] = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName", contactToUpdate.ContactEmailTypeID);
            return View(contactToUpdate);
        }

        //Created by Sandip Acharya
        //converted to archived
        // GET: Contact/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contact = await _context.Contacts
                .Include(c => c.ContactEmailType)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        //Created by Sandip Acharya
        //converted to Archived
        // POST: Contact/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                contact.IsArchived = true;  // changges made by sandip from remove to archive
                _context.Contacts.Update(contact);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Contact successfully archived!";
            return RedirectToAction(nameof(Index));
        }



        //Created by Sandip Acharya
        // GET: Contact/Archived
        public async Task<IActionResult> Archived()
        {
            var archivedContacts = await _context.Contacts
                .Where(c => c.IsArchived)
                .Include(c => c.ContactEmailType)
                .ToListAsync();
            return View(archivedContacts);
        }
        //Created by Sandip Acharya
        //Recover
        // GET: Contact/Recover/5
        public async Task<IActionResult> Recover(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contact = await _context.Contacts
                .Include(c => c.ContactEmailType)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        //Created by Sandip Acharya
        //Recover Contacts
        // POST: Contact/Recover/5 
        [HttpPost, ActionName("Recover")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecoverConfirmed(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            contact.IsArchived = false;
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Contact successfully recovered.";
            return RedirectToAction(nameof(Index));
        }


        //Created by Sandip Acharya
        //PopulateDropDownLists  
        private void PopulateDropDownLists()
        {
            var departments = _context.Contacts
                .Select(c => c.ContactDepartment)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            ViewBag.ContactDepartment = new SelectList(departments);

            var emailTypes = _context.ContactEmailTypes
                .OrderBy(e => e.ContactEmailTypeName)
                .ToList();

            ViewBag.ContactEmailTypeID = new SelectList(emailTypes, "ID", "ContactEmailTypeName");
        }

        //Download Contacts 

        public IActionResult Download()
        {
            // Fetch contacts from the database
            var contacts = _context.Contacts
                .Include(c => c.MemberContacts) 
                .ThenInclude(mc => mc.Member)
                .Select(c => new
                {
                    FirstName = c.ContactFirstName,
                    LastName = c.ContactLastName,
                    PhoneNumber = c.ContactPhone,
                    EmailAddress = c.ContactEmail,
                    Department = c.ContactDepartment,
                    EmailType = c.ContactEmailType != null ? c.ContactEmailType.ContactEmailTypeName : "N/A", // Extract meaningful data
                    Member = c.MemberContacts.Any()
                ? string.Join(", ", c.MemberContacts.Select(m => m.Member.MemberName))
                : "None" // Extract only the names
                })
                .ToList();

            if (contacts.Count == 0)
            {
                return NotFound("No contacts found.");
            }

            using (var excel = new ExcelPackage())
            {
                var workSheet = excel.Workbook.Worksheets.Add("Contacts");

                // Add Title
                workSheet.Cells[1, 1].Value = "Contacts Report";
                using (var titleRange = workSheet.Cells[1, 1, 1, 7])
                {
                    titleRange.Merge = true;
                    titleRange.Style.Font.Bold = true;
                    titleRange.Style.Font.Size = 18;
                    titleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                // Add Timestamp
                DateTime utcDate = DateTime.UtcNow;
                TimeZoneInfo estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                DateTime localDate = TimeZoneInfo.ConvertTimeFromUtc(utcDate, estZone);
                workSheet.Cells[2, 7].Value = "Generated: " + localDate.ToString("yyyy-MM-dd HH:mm");
                workSheet.Cells[2, 7].Style.Font.Size = 12;
                workSheet.Cells[2, 7].Style.Font.Bold = true;
                workSheet.Cells[2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                // Load data into worksheet starting from row 3
                workSheet.Cells[3, 1].LoadFromCollection(contacts, true);

                // Style headers (row 3, columns 1 to 7)
                using (var headings = workSheet.Cells[3, 1, 3, 7])
                {
                    headings.Style.Font.Bold = true;
                    headings.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headings.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                }

                // Autofit columns
                workSheet.Cells.AutoFitColumns();

                // Convert the Excel file to byte array and return it
                byte[] fileBytes = excel.GetAsByteArray();
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Contacts.xlsx");
            }
        }
        private bool ContactExists(int id)
        {
            return _context.Contacts.Any(e => e.ID == id);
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
            return Json(new { 
                success = true, 
                message = "Department added successfully.", 
                text = department 
            });
        }
    }
}
