using ConstructionApp.Shared;

namespace ConstructionAppServer

{
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.AspNetCore.SignalR.Client;

    public class NotificationHub : Hub
    {
        public NotificationHub(UserService userservice, SiteDatabase sitedb, PhaseDatabase phasedb, OwnerDatabase ownerdb)
        {
            this.UserService = userservice;
            this.SiteDb = sitedb;
            this.PhaseDb = phasedb;
            this.OwnerDb = ownerdb;
        }
        private readonly UserService UserService;
        private readonly SiteDatabase SiteDb;
        private readonly PhaseDatabase PhaseDb;
        private readonly OwnerDatabase OwnerDb;

        public async Task SendTestMessage(string message)
        {
            await Clients.All.SendAsync("RecieveNotification", message);
        }

        public bool RegisterUser(User user)
        {
            return UserService.Register(user);



        }
        public bool UserExists(User user)
        {
            return UserService.UserExists(user);

        }
        public bool VerifyUser(User user)
        {
            return UserService.UserVerify(user);
        }
        public Contractor? GetContractor(User user)
        {
            return UserService.GetContractor(user);
        }

        public int GetRole(User user)
        {
            return UserService.GetRole(user);
        }


        public bool AddSite(ConstructionSite site)
        {
            return SiteDb.AddSite(site);
        }

        public List<ConstructionSite> GetAllSites()
        {
            return SiteDb.GetAllSites();
        }

        public bool AddPhase(ConstructionPhase phase)
        {
            return PhaseDb.AddPhase(phase);
        }

        public bool UpdatePhase(ConstructionPhase phase)
        {
            return PhaseDb.UpdatePhase(phase);
        }

        public List<ConstructionPhase> GetPhasesBySite(int siteId)
        {
            return PhaseDb.GetPhasesBySite(siteId);
        }

        public Owner? GetOwner(User user)
        {
            return OwnerDb.GetOwner(user);
        }

        public List<ConstructionSite> GetSitesByOwner(int ownerId)
        {
            return SiteDb.GetSitesByOwner(ownerId);
        }
    }
}

