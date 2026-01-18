using Microsoft.AspNetCore.Mvc;
using ResourceManagement.Shared;

namespace ResourceManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        // Tymczasowa lista "baza danych" w pamięci
        private static List<Resource> _resources = new List<Resource>
        {
            new Resource { Id = 1, Name = "Laptop Dell", Type = "Sprzęt", Location = "Biuro", IsAvailable = true },
            new Resource { Id = 2, Name = "Sala Konferencyjna", Type = "Sala", Location = "Piętro 1", IsAvailable = false }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Resource>> Get()
        {
            return Ok(_resources);
        }

        [HttpPost]
        public ActionResult Add(Resource newResource)
        {
            newResource.Id = _resources.Max(r => r.Id) + 1;
            newResource.LastUpdated = DateTime.UtcNow;
            _resources.Add(newResource);
            return CreatedAtAction(nameof(Get), new { id = newResource.Id }, newResource);
        }
    }
}