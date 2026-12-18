using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Domain.Entities
{
    public class Doctor
    {
        public long DoctorId { get; private set; }

        public string DoctorName { get; private set; }

        public string DoctorDescription { get; private set; }


        private Doctor() { } // for EF

        private Doctor(string doctorName, string doctorDescription)
        {
            DoctorName = doctorName;
            DoctorDescription = doctorDescription;
        }

        public static Doctor Create(string doctorName, string doctorDescription)
        {
            // 
            RunValidation(doctorName, doctorDescription);

            return new Doctor(doctorName, doctorDescription);
        }

        private static void RunValidation(string doctorName, string doctorDescription)
        {
            // Run validation
        }
    }
}
