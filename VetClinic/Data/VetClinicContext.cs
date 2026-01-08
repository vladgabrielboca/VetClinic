using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetClinic.Models;

namespace VetClinic.Data
{
    public class VetClinicContext : IdentityDbContext
    {
        public VetClinicContext (DbContextOptions<VetClinicContext> options)
            : base(options)
        {
        }
        public DbSet<Owner> Owners { get; set; } = default!;
        public DbSet<Pet> Pets { get; set; } = default!;
        public DbSet<Vet> Vets { get; set; } = default!;
        public DbSet<Service> Services { get; set; } = default!;
        public DbSet<Appointment> Appointments { get; set; } = default!;
    }
}
