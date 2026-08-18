using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class VISRepo : IVISRepo
    {
        private VISDbContext _dbContext;

        public VISRepo()
        {
            _dbContext = new VISDbContext();
        }


        public bool AddCity(City city)
        {
            if(city == null)
                return false;
            try
            {
                _dbContext.Cities.Add(city);
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool AddVoter(Voter voters)
        {
           if(voters == null) return false;
            try
            {
                _dbContext.Voters.Add(voters);
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool DeleteVoter(int id)
        {
            Voter voter = null;
            try
            {
                voter = _dbContext.Voters.Find(id);
                _dbContext.Voters.Remove(voter);
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public Voter FindByPK(int id)
        {
            Voter voter = null;

            try
            {
                voter = _dbContext.Voters.Find(id);

            }
            catch
            {
                return null;
            }
            return voter;
        }

        public List<Voter> FindVoterByName(string name)
        {
            return _dbContext.Voters.Where(u=> u.VoterName == name).ToList();
        }

        public List<City> GetAllCities()
        {
           return _dbContext.Cities.ToList();
        }

        public List<Voter> GetVoterList()
        {
            return _dbContext.Voters.ToList();
        }

        public bool UpdateVoter(Voter voterinfo)
        {
            if (voterinfo == null)
                return false;
            Voter voter = null;
            try
            {
                voter = _dbContext.Voters.Find(voterinfo.VoterId);
                voter.Age = voterinfo.Age;
                voter.VoterName = voterinfo.VoterName;
                voter.Gender = voterinfo.Gender;
                voter.PhoneNumber = voterinfo.PhoneNumber;
                voter.EmailId = voterinfo.EmailId;
                voter.Dob = voterinfo.Dob;
                voter.City = voterinfo.City;
                _dbContext.SaveChanges();
            }
            catch
            {
                return false;
            }
            return true;
        }

        public AdminUser ValidateUser(string emailid, string password)
        {
            AdminUser adminUser = null;

            try
            {
                adminUser = _dbContext.AdminUsers.Where(u => u.EmailId == emailid &&
                             u.Password == password).FirstOrDefault();
            }
            catch
            {
                adminUser=null;
            }
            return adminUser;
        }
    }
}
