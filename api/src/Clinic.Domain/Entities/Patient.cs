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

        public DateOnly DateOfBirth { get; private set; }

        public string NationalID { get; private set; }

        private Patient() { } // for EF

        private Patient(string patientName, string mobileNumber, string email, DateOnly dateOfBirth, string nationalID)
        {
            PatientName = patientName;
            MobileNumber = mobileNumber;
            Email = email;
            DateOfBirth = dateOfBirth;
            NationalID = nationalID;
        }

        public static Patient Create(string patientName, string mobileNumber, string email, DateOnly dateOfBirth, string nationalID)
        {
            RunValidation(patientName, mobileNumber, email, dateOfBirth, nationalID);
            return new Patient(patientName, mobileNumber, email, dateOfBirth, nationalID);
        }

        private static void RunValidation(string patientName, string mobileNumber, string email, DateOnly dateOfBirth, string nationalID)
        {
            // Run validation
        }
    }
}
