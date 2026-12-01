using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TankManagementAPI.Data;
using TankManagementAPI.Models;

namespace TankManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TanksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TanksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/tanks
        // Get all tanks
        [HttpGet]
        public async Task<IActionResult> GetAllTanks()
        {
            var tanks = await _context.Tanks.ToListAsync();

            return Ok(tanks);
        }

        // 2. GET: api/tanks/1
        // Get tank by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTankById(int id)
        {
            var tank = await _context.Tanks.FindAsync(id);

            if (tank == null)
            {
                return NotFound("Tank not found.");
            }

            return Ok(tank);
        }

        // 3. POST: api/tanks
        // Create a new tank
        [HttpPost]
        public async Task<IActionResult> CreateTank(Tank tank)
        {
            if (tank.CurrentWaterLevelLitres > tank.CapacityLitres)
            {
                return BadRequest(
                    "Current water level cannot exceed tank capacity.");
            }

            tank.TankId = 0;
            tank.LastUpdated = DateTime.UtcNow;

            _context.Tanks.Add(tank);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetTankById),
                new { id = tank.TankId },
                tank);
        }

        // 4. PUT: api/tanks/1
        // Update an existing tank
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTank(int id, Tank updatedTank)
        {
            var existingTank = await _context.Tanks.FindAsync(id);

            if (existingTank == null)
            {
                return NotFound("Tank not found.");
            }

            if (updatedTank.CurrentWaterLevelLitres >
                updatedTank.CapacityLitres)
            {
                return BadRequest(
                    "Current water level cannot exceed tank capacity.");
            }

            existingTank.TankName = updatedTank.TankName;
            existingTank.Location = updatedTank.Location;
            existingTank.CapacityLitres = updatedTank.CapacityLitres;
            existingTank.CurrentWaterLevelLitres =
                updatedTank.CurrentWaterLevelLitres;
            existingTank.IsSensorInstalled =
                updatedTank.IsSensorInstalled;
            existingTank.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(existingTank);
        }

        // 5. DELETE: api/tanks/1
        // Delete a tank
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTank(int id)
        {
            var tank = await _context.Tanks.FindAsync(id);

            if (tank == null)
            {
                return NotFound("Tank not found.");
            }

            _context.Tanks.Remove(tank);
            await _context.SaveChangesAsync();

            return Ok("Tank deleted successfully.");
        }
    }
}