using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
        {
            var query = DataStore.Reservations.AsQueryable();

            if (date.HasValue) query = query.Where(res => res.Date.Date == date.Value.Date);
            if (!string.IsNullOrEmpty(status)) query = query.Where(res => res.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            if (roomId.HasValue) query = query.Where(res => res.RoomId == roomId);

            return Ok(query.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
            if (res == null) return NotFound();
            return Ok(res);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Reservation res)
        {
            if (res.EndTime <= res.StartTime) return BadRequest("End time must be after start time.");

            var room = DataStore.Rooms.FirstOrDefault(r => r.Id == res.RoomId);
            if (room == null) return NotFound("Target room does not exist.");
            if (!room.IsActive) return BadRequest("Room is currently inactive.");

            bool collision = DataStore.Reservations.Any(r => 
                r.RoomId == res.RoomId && 
                r.Date.Date == res.Date.Date &&
                r.Status != "cancelled" &&
                res.StartTime < r.EndTime && res.EndTime > r.StartTime);

            if (collision) return Conflict("Time slot overlap detected.");

            res.Id = DataStore.Reservations.Any() ? DataStore.Reservations.Max(r => r.Id) + 1 : 1;
            DataStore.Reservations.Add(res);

            return CreatedAtAction(nameof(GetById), new { id = res.Id }, res);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var res = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
            if (res == null) return NotFound();

            DataStore.Reservations.Remove(res);
            return NoContent();
        }
    }
}