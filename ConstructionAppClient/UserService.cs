using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConstructionApp.Shared;
namespace ConstructionAppClient
{
    public class UserService
    {
        private readonly DatabaseManager dbmanager;
        public UserService() : this(ApiSession.Database) { }
        public UserService(DatabaseManager dbmanager)
        {
            this.dbmanager = dbmanager;
        }

        public Task<List<Worker>> GetWorkersAsync()
        {
            ApiSession.RequireRole(User.Role.Contractor);
            return Task.Run(() => dbmanager.GetAllWorkers());
        }
        public bool Register(User user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.username) || string.IsNullOrWhiteSpace(user.password) ||
                string.IsNullOrWhiteSpace(user.email) || !Enum.IsDefined(typeof(User.Role), user.role))
                throw new ArgumentException("Enter a username, password, email, and valid role.");
            if (dbmanager.UserExists(user))
            {
                return false; // User already exists
            }
            else
            {
                return dbmanager.RegisterUser(user);
            }
        }
        public bool UserExists(User user)
        {
            return dbmanager.UserExists(user);
        }
        public bool UserVerify(User user)
        {
            return dbmanager.VerifyUser( user);
        }
        public Contractor GetContractor(User user)
        {
            return dbmanager.GetContractor(user);
        }
        public Worker GetWorker(int worker)
        {
            return dbmanager.GetWorker(worker);
        }
        public bool AssignWorker(int siteid,int workerid)
        {
            return dbmanager.AssignWorkerToSite(siteid, workerid);
        }

        public int GetRole(User user)
        {
            return dbmanager.GetRole(user);
        }


        public List<AssignedSite> GetAssignedSites(User user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.username) || string.IsNullOrEmpty(user.password))
            {
                throw new ArgumentException("Sign in to view your assigned sites.");
            }
            return dbmanager.GetAssignedSites(user);
        }

        public Task<List<AssignedSite>> GetAssignedSitesAsync(User user)
        {
            var current = ApiSession.RequireRole(User.Role.Worker);
            if (user.userid != current.userid) throw new UnauthorizedAccessException("Invalid worker.");
            return Task.Run(() => GetAssignedSites(current));
        }

        public Task<bool> AssignWorkerToSiteAsync(User user, int siteId, int workerId)
        {
            var current = ApiSession.RequireRole(User.Role.Contractor);
            var contractor = GetContractor(current);
            if (user.userid != current.userid || contractor == null ||
                !dbmanager.GetContractorSites(contractor.ContractorID).Any(s => s.SiteID == siteId))
                throw new UnauthorizedAccessException("You can only assign workers to your own sites.");
            if (GetWorker(workerId) == null) throw new ArgumentException("The selected worker does not exist.");
            return Task.Run(() => AssignWorker(siteId, workerId));
        }
    }
}


