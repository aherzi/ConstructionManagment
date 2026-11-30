using ConstructionApp.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ConstructionAppServer
{
    [ApiController]
    [Route("api/progressupdates")]
    public class UpdateController : ControllerBase
    {
        private readonly ProgressUpdateService _progressUpdateService;
        private readonly DatabaseManager _databaseManager;
        private readonly ILogger<UpdateController> logger;

        public UpdateController(ProgressUpdateService service, DatabaseManager databaseManager, ILogger<UpdateController> logger)
        {
            _progressUpdateService = service;
            _databaseManager = databaseManager;
            this.logger = logger;
        }

        [Authorize(Roles = "Worker")]
        [HttpPost]
        public async Task<IActionResult> SubmitUpdate(
            [FromBody] SubmitUpdateDTO update)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId) || userId <= 0)
                return Unauthorized("A valid signed-in user is required.");

            try
            {
                int? workerId = _databaseManager.GetWorkerIDForUser(userId);
                if (!workerId.HasValue)
                    return Forbid();
                int updateId = await _progressUpdateService.SubmitUpdateAsync(update, workerId.Value);
                return Ok(new { updateId });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Problem(statusCode: StatusCodes.Status403Forbidden, detail: ex.Message);
            }
            catch (ArgumentException ex)
            {
                return Problem(statusCode: StatusCodes.Status400BadRequest, detail: ex.Message);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Could not save an update for site {SiteId}.", update.SiteID);
                return Problem(statusCode: StatusCodes.Status500InternalServerError,
                    detail: "The server could not save the update and photo. Check the server log for details.");
            }
        }
    }
}
