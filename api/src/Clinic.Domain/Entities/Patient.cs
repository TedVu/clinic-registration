using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Domain.Entities
{
    public class Patient
    {
        private long PatientId { get; set; }

        private string PatientName { get; set; }

        private string MobileNumber { get; set; }

        private string Email { get; set; }

        private Patient() { } // for EF

        private Patient(string patientName, string mobileNumber, string email)
        {
            PatientName = patientName;
            MobileNumber = mobileNumber;
            Email = email;
        }

        public static Patient Create(string patientName, string mobileNumber, string email)
        {
            RunValidation(patientName, mobileNumber, email);
            return new Patient(patientName, mobileNumber, email);
        }

        private static void RunValidation(string patientName, string mobileNumber, string email)
        {
            // Run validation
        }
    }
}
