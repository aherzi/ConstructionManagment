using ConstructionApp.Shared;
using Microsoft.AspNetCore.SignalR;

namespace ConstructionAppServer
{
    public class ProgressUpdateService
    {
        private readonly DatabaseManager Dbmanager;
        private readonly IHubContext<NotificationHub> HubContext;
        private readonly ILogger<ProgressUpdateService> logger;

        public ProgressUpdateService(DatabaseManager dbManager,IHubContext<NotificationHub> hubContext, ILogger<ProgressUpdateService> logger)
        {
            Dbmanager = dbManager;
            HubContext = hubContext;
            this.logger = logger;
        }
        public async Task<int> SubmitUpdateAsync(SubmitUpdateDTO dto, int workerId)
        {
            if (dto.SiteID <= 0 || dto.PhaseID <= 0)
                throw new ArgumentException("Select an assigned site and construction phase.");
            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Enter a progress description.");
            PhotoUpload.GetExtension(dto.Photo);
            // Verify worker is assigned to site
            if (!Dbmanager.IsWorkerAssigned(workerId, dto.SiteID))
            {
                throw new UnauthorizedAccessException(
                    "Worker is not assigned to this site.");
            }

            // Verify phase belongs to site
            if (!Dbmanager.IsPhaseInSite(dto.PhaseID, dto.SiteID))
            {
                throw new ArgumentException("The selected phase does not belong to this site.");
            }

            // Retrieve assigned contractor's UserID
            int contractorUserId =Dbmanager.GetContractorUserID(dto.SiteID);

            // Create progress update

            ProgressUpdate update = new ProgressUpdate();

            update.SiteID = dto.SiteID;
            update.PhaseID = dto.PhaseID;
            update.WorkerID = workerId;
            update.Description = dto.Description;
            update.DateSubmitted = DateTime.UtcNow;
            update.Status = "Pending";
            // Save update and photo
            int updateId = await Dbmanager.SaveProgressUpdateAsync(update, dto.Photo);

            // Notify assigned contractor
            try
            {
                await HubContext.Clients.User(contractorUserId.ToString())
                    .SendAsync("ReceiveNotification",
                    "A worker has submitted a new progress update.");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Update {UpdateId} was saved but the live notification failed.", updateId);
            }
            return updateId;
        }

    }
}
