using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Domain.Entities
{
    public class Patient
    {
        public long PatientId { get; private set; }

        public string PatientName { get; private set; }

        public string MobileNumber { get; private set; }

        public string Email { get; private set; }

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
