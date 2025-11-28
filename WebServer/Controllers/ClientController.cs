using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedLibrary;
using System.Threading.Tasks;
using WebServer.Data;
using WebServer.Models;

namespace WebServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly DBManager _context;

        public ClientController(DBManager context)
        {
            _context = context;
        }

        // Add [FromBody] if needed
        [HttpPost]
        public async Task<ActionResult<Client>> ConnectClient(Client client)
        {
            if (_context.Clients == null)
            {
                return Problem("Entity set 'DBManager.Clients'  is null.");
            }

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetClient", new { id = client.ClientId }, client);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> RequestUsers()
        {
            if (_context.Clients == null)
            {
                return NotFound();
            }
            return await _context.Clients.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetClient(int clientId)
        {
            if (_context.Clients == null)
            {
                return NotFound();
            }
            var client = await _context.Clients.FindAsync(clientId);
            if (client == null)
            {
                return NotFound();
            }
            return client;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClient(int clientId, Client client)
        {
            if (clientId != client.ClientId)
            {
                return BadRequest();
            }

            _context.Entry(client).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                bool exist = (_context.Clients?.Any(e => e.ClientId == clientId)).GetValueOrDefault();
                if (!exist)
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DisconnectClient(int id)
        {
            if (_context.Clients == null)
            {
                return NotFound();
            }
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
