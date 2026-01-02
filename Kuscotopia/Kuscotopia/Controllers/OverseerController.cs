using Common.Entities;
using Kuscotopia.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Kuscotopia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OverseerController : ControllerBase
    {
        //Dependency Injection for queueService
        private readonly QueueService queueService;

        //Constructor for dependency injection
        public OverseerController(QueueService queueService)
        {
            this.queueService = queueService;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] int workCount)
        {
            //Makes sure work count is the right size
            if (workCount < 1 || workCount > 10)
            {
                return BadRequest(new { error = "work count must be between 1 and 10" });
            }

            //Calls queueWorkAsync to add messages
            await queueService.QueueWorkAsync(workCount);

            //Return a successful post
            return StatusCode(202, new { message = "Worker Queued" });
        }
    }
}
