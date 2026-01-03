using ContactlistAPI.Data;
using ContactlistAPI.DTOs;
using ContactlistAPI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactlistAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CallHistoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CallHistoryController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateCallHistoryDto request)
        {
            if (!ModelState.IsValid) 
            { 
                return BadRequest(ModelState);
            }
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == request.UserId && u.IsActive);
            if (!userExists) {
                return NotFound("User not found.");
            }
            if (request.CallEndDateTime <= request.CallStartDateTime)
            {
                return BadRequest("Call end time must be greater than start time.");
            }

            var callHistory = new CallHistory
            {
                UserId = request.UserId,
                CallFrom = request.CallFrom,
                CallTo = request.CallTo,
                CallStartDateTime = request.CallStartDateTime,
                CallEndDateTime = request.CallEndDateTime

            };
            _context.CallHistories.Add(callHistory);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByUser),
                new { userId = request.UserId },
                new { callHistory.Id }
            );
        }
        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var history = await _context.CallHistories
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CallStartDateTime)
                .Select(c => new CallHistoryResponseDto
                {
                    Id = c.Id,
                    CallFrom = c.CallFrom,
                    CallTo = c.CallTo,
                    CallStartDateTime = c.CallStartDateTime,
                    CallEndDateTime =c.CallEndDateTime.Value
                })
                .ToListAsync();
            return Ok(history);
        }
        [HttpGet("recent/{userId:int}")]
        public async Task<IActionResult> GetRecent(int userId, [FromQuery] int count=20)
        {
            if (count <= 0 || count > 10)
                count = 20;
            var history = await _context.CallHistories
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CallStartDateTime)
                .Take(count)
                .Select(c => new CallHistoryResponseDto
                {
                    Id=c.Id,
                    CallFrom=c.CallFrom,
                    CallTo=c.CallTo,
                    CallStartDateTime = c.CallStartDateTime,
                    CallEndDateTime=c.CallEndDateTime.Value
                })
                .ToListAsync();
            return Ok(history);
        }

    }
}
