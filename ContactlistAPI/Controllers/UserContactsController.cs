using ContactlistAPI.Data;
using ContactlistAPI.DTOs;
using ContactlistAPI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ContactlistAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserContactsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UserContactsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserContactDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == request.UserId && u.IsActive);
            if (!userExists) 
            {
                return NotFound("User not found");
            }
            var mobileExists = await _context.UserContacts
                .AnyAsync(c => c.UserId == request.UserId && c.Mobile == request.Mobile);
            if (mobileExists)
                return Conflict("Contact with this mobile already exists");

            var contact = new UserContact
            {
                UserId = request.UserId,
                ContactName = request.ContactName,
                Mobile = request.Mobile,
                SecondaryMobile = request.SecondaryMobile,
                Email = request.Email,
                Address = request.Address,
                Birthdate = request.Birthdate,
            };

            _context.UserContacts.Add(contact);
            await _context.SaveChangesAsync();

            if (request.GroupIds.Any())
            {
                var validGroupIds = await _context.UserGroups
                    .Where(g => g.UserId == request.UserId && request.GroupIds.Contains(g.Id))
                    .Select(g => g.Id)
                    .ToListAsync();
                var mappings = validGroupIds.Select(gid => new UserGroupContact
                {
                    UserContactId = contact.Id,
                    UserGroupId = gid
                });
                _context.UserGroupContacts.AddRange(mappings);
                await _context.SaveChangesAsync();
            }
            return CreatedAtAction(nameof(GetById),
                new { userId = request.UserId, contactId = contact.Id },
                new { contact.Id }

            );

        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var contacts=await _context.UserContacts 
                .Where(c=>c.UserId== userId)
                .Select(c=>new UserContactResponseDto
                {
                    Id=c.Id,
                    ContactName=c.ContactName,
                    Mobile=c.Mobile,
                    SecondaryMobile=c.SecondaryMobile,
                    Birthdate=c.Birthdate,
                    Groups=c.UserGroupContacts
                        .Select(gc=>gc.UserGroup.GroupName)
                        .ToList()
                })
                .ToListAsync();
            return Ok(contacts);
        }

        [HttpGet("{userId:int}/{contactId:int}")]
        public async Task<IActionResult> GetById(int userId,int contactId)
        {
            var contact=await _context.UserContacts 
               .Where(c=>c.Id==contactId && c.UserId==userId)
               .Select(c=>new UserContactResponseDto
               {
                   Id=c.Id,
                   ContactName=c.ContactName,
                   Mobile=c.Mobile,
                   SecondaryMobile=c.SecondaryMobile,
                   Birthdate=c.Birthdate,
                   Email=c.Email,
                   Address=c.Address,
                   Groups=c.UserGroupContacts
                        .Select(gc=>gc.UserGroup.GroupName)
                        .ToList()
               })
               .FirstOrDefaultAsync();
            if(contact==null)
            {
                return NotFound();
            }
            return Ok(contact);
        }
        [HttpDelete("{userId:int}/{contactId:int}")]
        public async Task<IActionResult> Delete(int userId,int contactId)
        {
            var contact=await _context.UserContacts 
                .Include(c=>c.UserGroupContacts)
                .FirstOrDefaultAsync(c=>c.Id==contactId && c.UserId==userId);

            if (contact == null) 
            {
                return NotFound();
            }

            _context.UserGroupContacts.RemoveRange(contact.UserGroupContacts);
            _context.UserContacts.Remove(contact);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserContactDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var contact = await _context.UserContacts
                .Include(c => c.UserGroupContacts)
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.UserId == request.UserId);
            if (contact == null) 
            {
                return NotFound("Contact not found for this user.");
            }

            //update fields
            contact.ContactName=request.ContactName;
            contact.Mobile=request.Mobile;
            contact.SecondaryMobile=request.SecondaryMobile;
            contact.Email=request.Email;
            contact.Address=request.Address;
            contact.Birthdate=request.Birthdate;

            //update group mappings
            _context.UserGroupContacts.RemoveRange(contact.UserGroupContacts);

            if(request.GroupIds.Any())
            {
                var validGroupIds=await _context.UserGroups 
                    .Where(g=>g.UserId==request.UserId && request.GroupIds.Contains(g.Id))
                    .Select(g=>g.Id)
                    .ToListAsync();
                var mappings = validGroupIds.Select(gid => new UserGroupContact
                {
                    UserContactId = contact.Id,
                    UserGroupId = gid

                });
                _context.UserGroupContacts.AddRange(mappings);
            }
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] int userId,
            [FromQuery] string query
        )
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Search query cannot be empty.");


            query = query.Trim();
            var contacts = await _context.UserContacts
                .Where(c =>
                    c.UserId == userId &&
                    (
                        c.Mobile.Contains(query) ||
                        (c.SecondaryMobile != null && c.SecondaryMobile.Contains(query)) ||
                        (c.Email != null && c.Email.Contains(query))
                    )
                )
                .Select(c => new UserContactResponseDto
                {
                    Id = c.Id,
                    ContactName = c.ContactName,
                    Mobile = c.Mobile,
                    Email = c.Email,
                    Address = c.Address,
                    Birthdate = c.Birthdate,
                    Groups = c.UserGroupContacts
                            .Select(gc => gc.UserGroup.GroupName)
                            .ToList()
                })
                .OrderBy(c => c.ContactName)
                .ToListAsync();
            return Ok(contacts);
        }
        [HttpGet("birthdays/{userId:int}/{month:int}")]
        public async Task<IActionResult> GetBirthdays(
                int userId,
                int month
           )
        {
            if (month < 1 || month > 12)
            {
                return BadRequest("Invalid month.");
            }
            var contacts = await _context.UserContacts
                .Where(c =>
                    c.UserId == userId &&
                    c.Birthdate.HasValue &&
                    c.Birthdate.Value.Month == month
                )
                .Select(c => new
                {
                    c.Id,
                    c.ContactName,
                    c.Birthdate.Value.Year,
                    Birthdate = c.Birthdate!.Value,
                })
                .OrderBy(c => c.Birthdate.Day)
                .ToListAsync();
            return Ok(contacts);
        }
    }
}
