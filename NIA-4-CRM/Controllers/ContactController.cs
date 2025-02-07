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
                           .Where(c => !c.IsArchived) // added by sandip to remove archived contacts from list
                           .Include(c => c.ContactEmailType)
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
            if (ModelState.IsValid)
            {
                _context.Add(contact);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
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
        public async Task<IActionResult> Edit(int id, [Bind("ID,ContactFirstName,ContactLastName,ContactPhone,ContactEmail,ContactDepartment,ContactEmailTypeID")] Contact contact)
        {
            if (id != contact.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contact);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactExists(contact.ID))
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
            ViewData["ContactEmailTypeID"] = new SelectList(_context.ContactEmailTypes, "ID", "ContactEmailTypeName", contact.ContactEmailTypeID);
            return View(contact);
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
        private bool ContactExists(int id)
        {
            return _context.Contacts.Any(e => e.ID == id);
        }
    }
}
