using System.ComponentModel.DataAnnotations;

namespace VetClinic.Models
{
    public class Owner
    {
        public int ID { get; set; }

        [Display(Name = "Nume Prenume")]
        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(50, MinimumLength = 3)]
        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Telefon")]
        [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Telefonul trebuie să înceapă cu 0 si sa aiba 10 cifre.")]
        public string? PhoneNumber { get; set; }
        public ICollection<Pet>? Pets { get; set; }
    }
}
