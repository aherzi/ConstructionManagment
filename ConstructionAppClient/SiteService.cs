using ConstructionApp.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    public class SiteService
    {
        private readonly DatabaseManager database;

        public SiteService() : this(ApiSession.Database)
        {
        }

        public SiteService(DatabaseManager database)
        {
            this.database = database;
        }

        public Task<List<Owner>> GetOwnersAsync()
        {
            ApiSession.RequireRole(User.Role.Contractor);
            return Task.Run(() => database.GetAllOwners());
        }

        public Task CreateSiteAsync(Site site)
        {
            User user = ApiSession.RequireRole(User.Role.Contractor);
            Contractor contractor = database.GetContractor(user);
            if (contractor == null)
            {
                throw new UnauthorizedAccessException("No contractor account is linked.");
            }

            site.contractor = contractor;
            return Task.Run(() => database.CreateSite(site));
        }

        public Task<List<Site>> GetContractorSitesAsync(int contractorId)
        {
            User user = ApiSession.RequireRole(User.Role.Contractor);
            Contractor contractor = database.GetContractor(user);
            if (contractor == null || contractor.ContractorID != contractorId)
            {
                throw new UnauthorizedAccessException("You can only view your own contractor sites.");
            }

            return Task.Run(() => database.GetContractorSites(contractorId));
        }
    }
}
