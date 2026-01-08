using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Pages.Vets
{
    public class IndexModel : PageModel
    {
        private readonly VetClinic.Data.VetClinicContext _context;

        public IndexModel(VetClinic.Data.VetClinicContext context)
        {
            _context = context;
        }

        public IList<Vet> Vet { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Vet = await _context.Vets.ToListAsync();
        }
    }
}
