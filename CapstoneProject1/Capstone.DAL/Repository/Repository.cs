using Capstone.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capstone.DAL.Repository
{
    public class Repository : IRepository
    {
        private readonly HelpDeskDbContext _context;

        public Repository(HelpDeskDbContext context)
        {
            _context = context;
        }

        public bool Authenticate(User user)
        {
            if (user == null ||
                string.IsNullOrWhiteSpace(user.UserName) ||
                string.IsNullOrWhiteSpace(user.Password))
            {
                return false;
            }

            return _context.Users
                .Any(u =>
                    u.UserName == user.UserName &&
                    u.Password == user.Password);
        }
        public List<ServiceRequest> ViewRequests()
        {
            return _context.ServiceRequests
                .Include(r => r.Status)
                .OrderByDescending(r => r.RaisedOn)
                .ToList();
        }

        public List<ServiceRequest> ViewRequests(string userName)
        {
            return _context.ServiceRequests
                .Include(r => r.Status)
                .Where(r => r.RaisedBy == userName)
                .OrderByDescending(r => r.RaisedOn)
                .ToList();
        }
        public int RaiseRequest(ServiceRequest newRequest)
        {
            if (newRequest == null)
            {
                return 0;
            }

            newRequest.RaisedOn = DateTime.Now;
            if (newRequest.ReqStatus <= 0)
            {                                                //?
                newRequest.ReqStatus = 1;
            }

            _context.ServiceRequests.Add(newRequest);
            _context.SaveChanges();

            return newRequest.RequestId;
        }

        public ServiceRequest? GetRequestById(int requestId)
        {
            return _context.ServiceRequests
                .Include(r => r.Status)
                .FirstOrDefault(r => r.RequestId == requestId);
        }
        public bool ReOpenRequest(ServiceRequest request)
        {
            if (request == null)
            {
                return false;
            }

            var existingRequest = _context.ServiceRequests
                .FirstOrDefault(r => r.RequestId == request.RequestId);

            if (existingRequest == null)
            {
                return false;
            }

            existingRequest.ReqStatus = 1;
            existingRequest.Description = request.Description;
            existingRequest.Details = request.Details;
            existingRequest.Justification = request.Justification;

            _context.SaveChanges();

            return true;
        }
        public List<ServiceRequest> GetRequestBySP(string userName)
        {
            return ViewRequests(userName);
        }
        public bool CloseRequest(int requestId)
        {
            var request = _context.ServiceRequests
                .FirstOrDefault(r => r.RequestId == requestId);

            if (request == null)
            {
                return false;
            }

            request.ReqStatus = 2;

            _context.SaveChanges();

            return true;
        }
        public bool DeleteRequest(int requestId)
        {
            var request = _context.ServiceRequests
                .FirstOrDefault(r => r.RequestId == requestId);

            if (request == null)
            {
                return false;
            }

            _context.ServiceRequests.Remove(request);
            _context.SaveChanges();

            return true;
        }

        public User? GetUser(string userName)
        {
            return _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.UserName == userName);
        }
    }
}
