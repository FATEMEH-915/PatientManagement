using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagmant
{
    public class Patient
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string PatientCode { get; set; }
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public Patient(string fullName,string phoneNumber, string patientCode)
        {
            FullName = fullName;
            PhoneNumber = phoneNumber;
            PatientCode = patientCode;
        }
        public override string ToString()
        {
            return FullName;
        }
    }
}
