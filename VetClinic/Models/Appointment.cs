using System.ComponentModel.DataAnnotations;

namespace VetClinic.Models
{
    public class Appointment
    {
        public int ID { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Data si Ora Programarii")]
        public DateTime Date { get; set; }

        [StringLength(200)]
        public string? Diagnosis { get; set; }

        public int PetID { get; set; }
        public Pet? Pet { get; set; }

        public int VetID { get; set; }
        public Vet? Vet { get; set; }

        public int ServiceID { get; set; }
        public Service? Service { get; set; }
    }
}
