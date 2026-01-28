using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeedController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SeedController> _logger;

        public SeedController(AppDbContext context, ILogger<SeedController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Seed the database with demo data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SeedDatabase()
        {
            try
            {
                _logger.LogInformation("Starting database seeding...");
                await DataSeeder.SeedAsync(_context);
                _logger.LogInformation("Database seeding completed successfully.");
                
                return Ok(new 
                { 
                    message = "Database seeded successfully with demo data",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while seeding database");
                return StatusCode(500, new 
                { 
                    message = "Error seeding database",
                    error = ex.Message 
                });
            }
        }
    }
}
