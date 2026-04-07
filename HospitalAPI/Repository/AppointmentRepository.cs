using System.Data;
using Microsoft.Data.SqlClient;

public class AppointmentRepository
{
    private readonly string _connection;

    public AppointmentRepository(IConfiguration config)
    {
        _connection = config.GetConnectionString("DefaultConnection") ?? "";
    }

    // ✅ BOOK APPOINTMENT (WITH ERROR HANDLING)
    public string BookAppointment(Appointment appt)
    {
        try
        {
            using SqlConnection con = new SqlConnection(_connection);
            SqlCommand cmd = new SqlCommand("sp_BookAppointment", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TimeSlotId", appt.TimeSlotId);
            cmd.Parameters.AddWithValue("@DoctorId", appt.DoctorId);
            cmd.Parameters.AddWithValue("@PatientId", appt.PatientId);
            cmd.Parameters.AddWithValue("@DoctorName", appt.DoctorName);
            cmd.Parameters.AddWithValue("@AppointmentDate", appt.AppointmentDate);

            con.Open();
            cmd.ExecuteNonQuery();

            return "Success";
        }
        catch (Exception ex)
        {
            return ex.Message; // 🔥 DB error return करेगा
        }
    }

    // ✅ GET ALL APPOINTMENTS
    public List<Appointment> GetAppointments()
    {
        List<Appointment> list = new();

        using SqlConnection con = new SqlConnection(_connection);
        SqlCommand cmd = new SqlCommand("sp_GetAppointments", con);
        cmd.CommandType = CommandType.StoredProcedure;

        con.Open();
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new Appointment
            {
                AppointmentId = Convert.ToInt32(dr["AppointmentId"]),
                PatientId = Convert.ToInt32(dr["PatientId"]),
                DoctorName = dr["DoctorName"].ToString(),
                AppointmentDate = Convert.ToDateTime(dr["AppointmentDate"]),
                Status = dr["Status"].ToString()
            });
        }

        return list;
    }
}