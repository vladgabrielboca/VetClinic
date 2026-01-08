using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetClinic.Models
{
    public class Pet
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Nume Animal")]
        [StringLength(30, ErrorMessage = "Numele nu poate fi mai lung de 30 de caractere.")]
        public String Name { get; set; }

        [Display(Name = "Rasa/Specie")]
        public String? Breed { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data Nasterii")]
        public DateTime BirthDate { get; set; }
        public int? OwnerID { get; set; }

        public Owner? Owner { get; set; }
    }
}
