using HospitalAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HospitalAPI.Repository
{
    public class PatientRepository
    {
        private readonly string _connection;

        public PatientRepository(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }

        public List<Patient> GetPatients()
        {
            List<Patient> list = new List<Patient>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                SqlCommand cmd = new SqlCommand("sp_GetPatients", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Patient
                    {
                        PatientId = Convert.ToInt32(dr["PatientId"]),
                        Name = dr["Name"].ToString(),
                        Age = Convert.ToInt32(dr["Age"]),
                        Gender = dr["Gender"].ToString(),
                        Phone = dr["Phone"].ToString()
                    });
                }
            }

            return list;

        }
        public void AddPatient(Patient patient)
        {
            using (SqlConnection con = new SqlConnection(_connection))
            {
                SqlCommand cmd = new SqlCommand("sp_AddPatient", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", patient.Name);
                cmd.Parameters.AddWithValue("@Age", patient.Age);
                cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                cmd.Parameters.AddWithValue("@Phone", patient.Phone);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeletePatient(int id)
        {
            using (SqlConnection con = new SqlConnection(_connection))
            {
                SqlCommand cmd = new SqlCommand("sp_DeletePatient", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PatientId", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }


}
