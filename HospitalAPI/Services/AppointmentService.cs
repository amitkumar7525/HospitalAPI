public class AppointmentService
{
    private readonly AppointmentRepository _repo;

    public AppointmentService(AppointmentRepository repo)
    {
        _repo = repo;
    }

    public void Book(Appointment appt)
    {
        _repo.BookAppointment(appt);
    }

    public List<Appointment> GetAll()
    {
        return _repo.GetAppointments();
    }
}
