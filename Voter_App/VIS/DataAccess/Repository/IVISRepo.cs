using DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public interface IVISRepo
    {
        public AdminUser ValidateUser(string emailid,string password);
        public bool AddCity(City city);
        public bool AddVoter(Voter voters);
        public bool UpdateVoter(Voter voterinfo);
        public bool DeleteVoter(int id);
        public Voter FindByPK(int id);
        public List<City> GetAllCities();
        public List<Voter> GetVoterList();

        public List<Voter> FindVoterByName(string name);
    }
}
