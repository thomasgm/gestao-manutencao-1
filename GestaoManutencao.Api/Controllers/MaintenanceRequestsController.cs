using GestaoManutencao.Core.Entities;
using GestaoManutencao.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestaoManutencao.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceRequestsController : ControllerBase
    {
        private readonly IMaintenanceRequestService _service;

        public MaintenanceRequestsController(IMaintenanceRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetRequests()
        {
            var requests = await _service.GetAllRequestsAsync();
            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MaintenanceRequest>> GetRequest(int id)
        {
            var request = await _service.GetRequestByIdAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            return Ok(request);
        }

        [HttpPost]
        public async Task<ActionResult<MaintenanceRequest>> CreateRequest(MaintenanceRequest request)
        {
            var createdRequest = await _service.CreateRequestAsync(request);
            return CreatedAtAction(nameof(GetRequest), new { id = createdRequest.Id }, createdRequest);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRequest(int id, MaintenanceRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("ID mismatch");
            }

            try
            {
                await _service.UpdateRequestAsync(request);
            }
            catch (System.ArgumentException)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            await _service.DeleteRequestAsync(id);
            return NoContent();
        }
    }
}
