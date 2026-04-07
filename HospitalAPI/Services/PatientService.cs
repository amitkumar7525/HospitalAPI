using HospitalAPI.Models;
using HospitalAPI.Repository;

public class PatientService
{
    private readonly PatientRepository _repo;

    public PatientService(PatientRepository repo)
    {
        _repo = repo;
    }

    public List<Patient> GetAllPatients()
    {
        return _repo.GetPatients();
    }

    public void AddPatient(Patient patient)
    {
        _repo.AddPatient(patient);
    }
}