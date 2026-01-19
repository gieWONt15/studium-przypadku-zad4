using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceManagement.API.Data;
using ResourceManagement.Shared;

namespace ResourceManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourcesController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Wstrzykujemy (Inject) naszą bazę danych do kontrolera
        public ResourcesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Resources
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Resource>>> Get()
        {
            // Pobieramy dane z prawdziwej tabeli SQL
            return await _context.Resources.ToListAsync();
        }

        // POST: api/Resources
        [HttpPost]
        public async Task<ActionResult<Resource>> Add(Resource newResource)
        {
            // Nadpisujemy datę na serwerową
            newResource.LastUpdated = DateTime.UtcNow;

            // Dodajemy do kontekstu i zapisujemy zmiany w bazie
            _context.Resources.Add(newResource);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = newResource.Id }, newResource);
        }
    }
}