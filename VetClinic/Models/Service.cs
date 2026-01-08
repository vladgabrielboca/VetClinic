using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetClinic.Models
{
    public class Service
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Denumire Serviciu")]
        [StringLength(50, ErrorMessage = "Numele nu poate fi mai lung de 50 de caractere.")]
        public String Name { get; set; }

        [Range(1, 5000, ErrorMessage = "Pretul trebuie sa fie intre 1 si 5000 RON")]
        [Column(TypeName = "decimal(6, 2)")]
        [Display(Name = "Pret (RON)")]
        public decimal Price { get; set; }

        [Range(10, 180, ErrorMessage = "Durata trebuie sa fie intre 10 si 180 minute")]
        [Display(Name = "Durata (in minute)")]
        public int DurationInMinutes { get; set; }
        
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
