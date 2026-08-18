using LHM.DataAccess.Models;
using LHM.DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LHM.Service.Services
{
    public class LHMService : ILHMService
    {
        private readonly ILHMRepo repo;

        public LHMService()
        {
            repo = new LHMRepo();
        }

        public bool AddAppointment(Appointment appointment)
        {
           return repo.AddAppointment(appointment);
        }

        public bool AddPatient(Patient patient)
        {
            return repo.AddPatient(patient);
        }

        public List<Appointment> GetAllAppointmentList()
        {
            return repo.GetAllAppointmentList();
        }

        public List<Patient> GetAllPatients()
        {
            return repo.GetAllPatients();
        }

        public Patient GetPatientById(int id)
        {
            return repo.GetPatientById(id);
        }
    }
}
