using HospitalAPI.Models;
using HospitalAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAPI.Controllers
{
    using Microsoft.AspNetCore.Authorization;

    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    
    {
        private readonly PatientService _service;

        public PatientController(PatientService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAllPatients());
        }
        private readonly PatientRepository _repo;

        public PatientController(PatientRepository repo)
        {
            _repo = repo;
        }

       
       
        [HttpPost]
        public IActionResult Add(Patient patient)
        {
            _repo.AddPatient(patient);
            return Ok("Patient Added Successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repo.DeletePatient(id);
            return Ok("Patient Deleted Successfully");
        }

    }
}