using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VetClinicMobile.Models
{
    public class AppointmentDto
    {
        public int ID { get; set; }
        public DateTime Date { get; set; }
        public string Diagnosis { get; set; }

        public int VetID { get; set; }
        public int PetID { get; set; }
        public int ServiceID { get; set; }
    }
}
