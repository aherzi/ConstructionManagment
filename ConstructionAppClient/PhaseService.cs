using ConstructionApp.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using System.Text;

namespace ConstructionAppClient
{
    public class PhaseService
    {
        public readonly DatabaseManager dbmanager;
        public PhaseService() : this(ApiSession.Database) { }
        public PhaseService(DatabaseManager database) { dbmanager = database; }

        public Task<List<Phase>> GetPhasesBySiteAsync(int siteId)
        {
            RequireSiteAccess(siteId, false);
            return Task.Run(() => dbmanager.GetPhasesBySite(siteId));
        }

        public Task<List<Site>> GetAllSitesAsync()
        {
            User user = ApiSession.RequireUser();
            return Task.Run(() => dbmanager.GetSitesForUser(user));
        }

        public Task<bool> AddPhaseAsync(Phase phase)
        {
            RequireSiteAccess(phase.site.SiteID, true);
            return Task.Run(() => dbmanager.AddPhase(phase));
        }

        public Task<bool> UpdatePhaseAsync(Phase phase)
        {
            RequireSiteAccess(phase.site.SiteID, true);
            return Task.Run(() => dbmanager.UpdatePhase(phase));
        }

        private void RequireSiteAccess(int siteId, bool editing)
        {
            User user = editing ? ApiSession.RequireRole(User.Role.Contractor) : ApiSession.RequireUser();
            if (!dbmanager.GetSitesForUser(user).Any(s => s.SiteID == siteId))
                throw new UnauthorizedAccessException("You cannot access this site.");
        }
        public bool AssignDefaultPhases(int siteId)
        {
            if (siteId <= 0)
                throw new ArgumentException("Invalid site ID.");

            return dbmanager.AssignDefaultPhases(siteId);
        }
    }
}


