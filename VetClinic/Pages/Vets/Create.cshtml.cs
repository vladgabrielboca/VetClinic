using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetClinic.Data;
using VetClinic.Models;
using Microsoft.AspNetCore.Authorization;

namespace VetClinic.Pages.Vets
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly VetClinic.Data.VetClinicContext _context;
        public CreateModel(VetClinic.Data.VetClinicContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Vet Vet { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Vets.Add(Vet);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
