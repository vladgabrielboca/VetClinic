using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly VetClinic.Data.VetClinicContext _context;

        public CreateModel(VetClinic.Data.VetClinicContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["VetID"] = new SelectList(_context.Vets, "ID", "FullName");

            var serviceList = _context.Services.Select(s => new
            {
                ID = s.ID,
                DisplayText = s.Name + " (" + s.Price + " RON)"
            }).ToList();

            ViewData["ServiceID"] = new SelectList(serviceList, "ID", "DisplayText");

            var petList = _context.Pets
                .Include(p => p.Owner)
                .ToList()
                .Select(p => new
                {
                    ID = p.ID,
                    DisplayText = p.Name + (p.Owner != null ? " (Stăpân: " + p.Owner.FullName + ")" : " (Fără Stăpân)")
                });
            ViewData["PetID"] = new SelectList(petList, "ID", "DisplayText");

            return Page();
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Appointments.Add(Appointment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
