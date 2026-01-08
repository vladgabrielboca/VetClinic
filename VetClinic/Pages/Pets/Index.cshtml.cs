using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Pages.Pets
{
    public class IndexModel : PageModel
    {
        private readonly VetClinic.Data.VetClinicContext _context;

        public IndexModel(VetClinic.Data.VetClinicContext context)
        {
            _context = context;
        }

        public IList<Pet> Pet { get;set; } = default!;

        [BindProperty(SupportsGet = true)]
        public String? SearchString { get; set; }   

        public async Task OnGetAsync()
        {
            var petsQuery = _context.Pets.
                Include(p => p.Owner).AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                petsQuery = petsQuery.Where(s =>
                    s.Name.Contains(SearchString) ||
                    (s.Owner != null && s.Owner.FullName.Contains(SearchString))
                );
            }

            Pet = await petsQuery.ToListAsync();
        }
    }
}
