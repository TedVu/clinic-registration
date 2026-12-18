namespace Clinic.Domain.Entities;

public class Booking
{

    public enum StatusEnum { BOOKED, INPROGRESS, COMPLETE}
    public long BookingId { get; private set; }
    
    public DateTime BookingDate { get; private set; }

    public long PatientId { get; private set; }

    public long DoctorId { get; private set; }

    public string? Description { get; private set; }

    public BookingStatus Status { get; private set; }

    private Booking()
    {
        // required by EF
    }

    private Booking(DateTime bookingDate, long patientId, long doctorId, string? description)
    {
        BookingDate = bookingDate;
        PatientId = patientId;
        DoctorId = doctorId;
        Description = description;
        Status = BookingStatus.BOOKED;
    }

    public static Booking Create(DateTime bookingDate, long patientId, long doctorId, string? description)
    {
        // validate
        RunBookingValidation();
        return new Booking(bookingDate, patientId, doctorId, description);
    }

    private static void RunBookingValidation( )
    {
        // run validation here
    }

    public void Cancel()
    {
        Status = BookingStatus.CANCEL;
    }

    public void Complete()
    {
        Status = BookingStatus.COMPLETE;

    }

    public void CheckIn()
    {
        Status = BookingStatus.INPROGRESS;
    }
}
