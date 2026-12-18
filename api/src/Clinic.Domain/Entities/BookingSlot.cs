using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Clinic.Domain.Entities
{
    public class BookingSlot
    {
        public long BookingSlotId { get; private set; }

        public DateTime StartTime { get; private set; }

        public string DoctorId { get; private set; }

        public DateTime EndTime { get; private set; }

        public BookingSlotStatus Status { get; private set; }

        private BookingSlot() { }

        private BookingSlot(DateTime startTime, DateTime endTime, string doctorId)
        {
            StartTime = startTime;
            EndTime = endTime;
            DoctorId = doctorId;
        }

        public static BookingSlot Create(DateTime startTime, DateTime endTime, string doctorId)
        {
            return new BookingSlot(startTime, endTime, doctorId);
        }

        public void Booked(BookingSlotStatus slotStatus)
        {
            Status = slotStatus;
        }

        public void Hold(BookingSlotStatus slotStatus)
        {
            Status = slotStatus;
        }

        public void Release(BookingSlotStatus slotStatus)
        {
            Status = slotStatus;
        }
    }
}
