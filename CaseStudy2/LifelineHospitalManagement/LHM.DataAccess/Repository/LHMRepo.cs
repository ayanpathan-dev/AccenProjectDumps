using LHM.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LHM.DataAccess.Repository
{
    public class LHMRepo : ILHMRepo
    {

        private readonly LHMDbContext db;

        public LHMRepo()
        {
            db = new LHMDbContext();
        }

        public bool AddPatient(Patient patient)
        {
            db.Patients.Add(patient);
            return db.SaveChanges() > 0;
        }     

        public Patient GetPatientById(int id)
        {
            return db.Patients.FirstOrDefault(x => x.PatientId == id);
        }

        public List<Patient> GetAllPatients()
        {
            return db.Patients.ToList();
        }

        public bool AddAppointment(Appointment appointment)
        {
            db.Appointments.Add(appointment);
            return db.SaveChanges() > 0;
        }

        public List<Appointment> GetAllAppointmentList()
        {
            return db.Appointments.Include(x=>x.Patient).ToList();
        }

       
    }
}
