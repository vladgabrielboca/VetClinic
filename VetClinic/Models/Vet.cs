using System.ComponentModel.DataAnnotations;

namespace VetClinic.Models
{
    public class Vet
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Nume Medic Veterinar")]
        [StringLength(50, MinimumLength = 3)]
        public String FullName { get; set; }

        [Required]
        [Display(Name = "Specializare")]
        public String Specialization { get; set; }

        [EmailAddress]
        public String EmailAddress { get; set; }

        [Phone]
        public String? Phone { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
