public class Appointment
{
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public string? DoctorName { get; set; }
    public DateTime AppointmentDate { get; set; }
    public int TimeSlotId { get; set; }
    public int DoctorId { get; set; }
    public string? Status { get; set; }
}
