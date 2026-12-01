using ConstructionApp.Shared;
using System;
using System.Threading.Tasks;

namespace ConstructionAppClient
{
    public class ProgressUpdateService
    {
        private readonly DatabaseManager database;
        public ProgressUpdateService() : this(ApiSession.Database)
        {
        }

        public ProgressUpdateService(DatabaseManager database)
        {
            this.database = database;
        }

        public async Task<int> SubmitUpdateAsync(SubmitUpdateDTO dto)
        {
            var user = ApiSession.RequireRole(User.Role.Worker);
            int userId = user.userid;
            if (dto == null || dto.SiteID <= 0 || dto.PhaseID <= 0 || string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Select a site, phase, and enter a progress description.");
            PhotoUpload.GetExtension(dto.Photo);
            int? workerId = database.GetWorkerIDForUser(userId);
            if (!workerId.HasValue || !database.IsWorkerAssigned(workerId.Value, dto.SiteID))
                throw new UnauthorizedAccessException("You are not assigned to this site.");
            if (!database.IsPhaseInSite(dto.PhaseID, dto.SiteID))
                throw new ArgumentException("The selected phase does not belong to this site.");
            var update = new ProgressUpdate
            {
                SiteID = dto.SiteID, PhaseID = dto.PhaseID, WorkerID = workerId.Value,
                Description = dto.Description.Trim(), DateSubmitted = DateTime.UtcNow, Status = "Pending"
            };
            int id = await database.SaveProgressUpdateAsync(update, dto.Photo, userId);
            if (ApiSession.Notifications != null) await ApiSession.Notifications.SendAsync(update.Notification);
            return id;
        }

        public async Task<bool> ReviewAsync(int updateId, bool approve)
        {
            User user = ApiSession.RequireRole(User.Role.Contractor);
            Notification notification = await Task.Run(() => database.ReviewProgressUpdate(updateId, user.userid, approve));
            if (notification != null && ApiSession.Notifications != null)
                await ApiSession.Notifications.SendAsync(notification);
            return true;
        }
    }
}

