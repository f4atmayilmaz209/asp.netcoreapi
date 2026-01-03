using ContactlistAPI.Data;
using ContactlistAPI.DTOs.MessageHistory;
using ContactlistAPI.Models.Entities;
using ContactlistAPI.Services.Securtiy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;

namespace ContactlistAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessageHistoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEncryptionService _encryption;


        public MessageHistoryController(
            ApplicationDbContext context, IEncryptionService encryption)
        {
            _context = context;
            _encryption = encryption;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMessageDto request)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userExists=await _context.Users 
                .AnyAsync(u=>u.Id==request.UserId && u.IsActive);
            if(!userExists) 
                return NotFound("user not found!");
            var encryptedText=_encryption.Encrypt(request.MessageText);

            var message = new MessageHistory
            {
                UserId = request.UserId,
                MessageFrom = request.MessageFrom,
                MessageTo = request.MessageTo,
                MessageText = encryptedText,
                SendDateTime = DateTime.UtcNow,
            };

            _context.MessageHistories.Add(message);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByUser),
                new { userId = request.UserId },
                new { message.Id }
            );

        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var messages=await _context.MessageHistories
                .Where(m=>m.UserId==userId)
                .OrderByDescending(m=>m.SendDateTime)
                .Select(m=>new MessageResponseDto
                {
                    Id=m.Id,
                    From=m.MessageFrom,
                    To=m.MessageTo,
                    MessageText = _encryption.Decrypt(m.MessageText),
                    SendDateTime=m.SendDateTime
                })
                .ToListAsync();
            return Ok(messages);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search (
            [FromQuery] int userId,
            [FromQuery] string query
        )
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query is required");
            query = query.Trim();

            var rawMessages = await _context.MessageHistories
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.SendDateTime)
                .ToListAsync();
            var contacts = await _context.UserContacts
                .Where(c => c.UserId == userId)
                .ToListAsync();
            var result = rawMessages
                .Select(m => new
                {
                    Message = m,
                    DecryptedText = _encryption.Decrypt(m.MessageText),
                    FromContact = contacts.FirstOrDefault(c => c.Mobile == m.MessageFrom),
                    ToContact = contacts.FirstOrDefault(c => c.Mobile == m.MessageTo)

                })
                .Where(x =>
                    x.DecryptedText.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    (x.FromContact != null &&
                    x.FromContact.ContactName.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                    (x.ToContact != null &&
                     x.ToContact.ContactName.Contains(query, StringComparison.OrdinalIgnoreCase))
                )
                .Select(x => new MessageResponseDto
                {
                    Id = x.Message.Id,
                    From = x.FromContact?.ContactName ?? x.Message.MessageFrom,
                    To = x.ToContact?.ContactName ?? x.Message.MessageTo,
                    MessageText = x.DecryptedText,
                    SendDateTime = x.Message.SendDateTime
                })
                .ToList();
            return Ok(result);
        }
        [HttpGet("contact")]
        public async Task<IActionResult> GetByContact(
            [FromQuery] int userId,
            [FromQuery] string mobile
        )
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return BadRequest("Mobile number is required");
            }
            mobile = mobile.Trim();

            var userExists = await _context.Users
                .AnyAsync(u => u.Id == userId && u.IsActive);
            if (!userExists)
            {
                return NotFound("User not found");
            }

            var messages = await _context.MessageHistories
                .Where(m => m.UserId == userId &&
                    (m.MessageFrom == mobile || m.MessageTo == mobile))
                .OrderBy(m => m.SendDateTime)
                .ToListAsync();

            var contact = await _context.UserContacts
                .FirstOrDefaultAsync(c =>
                    c.UserId == userId &&
                    (c.Mobile == mobile || c.SecondaryMobile == mobile
                ));
            var displayName = contact?.ContactName ?? mobile;

            var result = messages.Select(m => new MessageResponseDto
            {
                Id = m.Id,
                From = m.MessageFrom == mobile ? displayName : "You",
                To = m.MessageTo == mobile ? displayName : "You",
                MessageText = _encryption.Decrypt(m.MessageText),
                SendDateTime = m.SendDateTime
            });
            return Ok(result);
        }    
    }
}
