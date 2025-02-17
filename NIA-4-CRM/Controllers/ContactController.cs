using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NIA_4_CRM.Data;
using NIA_4_CRM.Models;

namespace NIA_4_CRM.Controllers
{
    public class ContactController : Controller
    {
        private readonly CrmContext _context;

        public ContactController(CrmContext context)
        {
            _context = context;
        }

        // GET: Contact
        public async Task<IActionResult> Index(string? SearchString, string? ContactDepartment, int? ContactEmailTypeID)
        {
            //Filter is created by Sandip Acharya
            // Data for Department and Email Type Filter DropDown Lists
            PopulateDropDownLists();

            // Start with Includes but make sure your expression returns an
            // IQueryable<Contact> so we can add filter and sort options later.
            var contacts = from c in _context.Contacts
                           .Include(c => c.ContactEmailType)
                        .Include(c => c.MemberContacts)
                            .ThenInclude(c => c.Member)
                           .AsNoTracking()
                           select c;

            // Add as many filters as needed
            if (!string.IsNullOrEmpty(ContactDepartment))
            {
                contacts = contacts.Where(c => c.ContactDepartment == ContactDepartment);
            }
            if (ContactEmailTypeID.HasValue)
            {
                contacts = contacts.Where(c => c.ContactEmailTypeID == ContactEmailTypeID);
            }
            if (!string.IsNullOrEmpty(SearchString))
            {
                contacts = contacts.Where(c => c.ContactLastName.ToUpper().Contains(SearchString.ToUpper())
                                            || c.ContactFirstName.ToUpper().Contains(SearchString.ToUpper()));
            }

            return View(await contacts.ToListAsync());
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


            ViewData["ContactEmailTypeID"] = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName", contactToUpdate.ContactEmailTypeID);
            return View(contactToUpdate);
        }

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

        // POST: Contact/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //PopulateDropDownLists  is Created By Sandip Acharya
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
        private bool ContactExists(int id)
        {
            return _context.Contacts.Any(e => e.ID == id);
        }
    }
}
