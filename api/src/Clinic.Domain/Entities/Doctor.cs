using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Domain.Entities
{
    public class Doctor
    {
        private long DoctorId { get; set; }

        private string DoctorName { get; set; }

        private string DoctorDescription { get; set; }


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
