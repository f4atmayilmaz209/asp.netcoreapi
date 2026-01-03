using ContactlistAPI.Data;
using ContactlistAPI.DTOs;
using ContactlistAPI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ContactlistAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserGroupsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UserGroupsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserGroupDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userExists=await _context.Users 
                .AnyAsync(u=>u.Id==request.UserId && u.IsActive);
            if (!userExists) 
            {
                return NotFound("User not found.");
            }

            var group = new UserGroup
            {
                UserId = request.UserId,
                GroupName = request.GroupName,
            };
            _context.UserGroups.Add(group);
            await _context.SaveChangesAsync();
            var response = new UserGroupResponseDto
            {
                Id = group.Id,
                GroupName = request.GroupName,
            };
            return CreatedAtAction(nameof(GetById), new { id = group.Id }, response);

        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var groups=await _context.UserGroups 
                .Where(g=>g.UserId==userId)
                .Select(g=>new UserGroupResponseDto
                {
                    Id=g.Id,
                    GroupName=g.GroupName

                })
                .ToListAsync();
            return Ok(groups);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var groups = await _context.UserGroups
                .Where(g => g.Id == id)
                .Select(g => new UserGroupResponseDto
                {
                    Id = g.Id,
                    GroupName = g.GroupName

                })
                .FirstOrDefaultAsync();
            return Ok(groups);
        }
        [HttpPut()]
        public async Task<IActionResult> Update(UpdateUserGroupDto request)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var group=await _context.UserGroups
                .FirstOrDefaultAsync(g=>g.Id==request.Id && g.UserId==request.UserId);
            if(group==null)
            {
                return NotFound("Group not found for this user.");
            }
            group.GroupName = request.GroupName;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{userId:int}/{groupId:int}")]
        public async Task<IActionResult> Delete(int userId,int groupId)
        {
            var group = await _context.UserGroups
                    .Include(g => g.UserGroupContacts)
                    .FirstOrDefaultAsync(g => g.Id == groupId && g.UserId == userId);
            if (group == null) 
            {
                return NotFound("Group not found for this user.");
            }
            if (group.UserGroupContacts.Any())
                return BadRequest("Group contains contacts.Remove the first.");
            
            _context.UserGroups.Remove(group);
            await _context.SaveChangesAsync();

            return NoContent();
        
        }
        [HttpGet("{userId:int}/{groupName}/contacts")]
        public async Task<IActionResult> GetGroupContacts(
            int userId,
            string groupName
        )
        {
            var group = await _context.UserGroups
                .Where(g => g.UserId == userId && g.GroupName == groupName)
                .Select(g => new
                {
                    g.Id,
                    Contacts=g.UserGroupContacts
                    .Select(gc=>new
                    {
                        gc.UserContact.Id,
                        gc.UserContact.ContactName,
                        gc.UserContact.Mobile,
                        gc.UserContact.Email
                    })
                })
                .FirstOrDefaultAsync();

            if (group == null)
                return NotFound("Group not found.");
            return Ok(group.Contacts);
            
        }
        [HttpPost("add-contact")]
        public async Task<IActionResult> AddContactToGroup(GroupContactDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var isValid = await _context.UserGroups
                .AnyAsync(g => g.Id == dto.UserGroupId && g.UserId == dto.UserId)
                && 
                await _context.UserContacts 
                .AnyAsync(c=>c.Id==dto.UserContactId && c.UserId == dto.UserId);

            if(!isValid)
                return BadRequest("Invalid group or contact");
            var exists = await _context.UserGroupContacts
                .AnyAsync(gc =>
                    gc.UserGroupId == dto.UserGroupId &&
                    gc.UserContactId == dto.UserContactId
                );
            if (exists)
                return Conflict("Contact already exists in group.");
            _context.UserGroupContacts.Add(new UserGroupContact
            {
                UserGroupId=dto.UserGroupId,
                UserContactId=dto.UserContactId,
            });
            await _context.SaveChangesAsync();
            return Ok("Contact added to group.");


        }
        [HttpDelete("remove-contact")]
        public async Task<IActionResult> RemoveContactFromGroup(GroupContactDto dto)
        {
            var mapping = await _context.UserGroupContacts
                .FirstOrDefaultAsync(gc =>
                    gc.UserGroupId == dto.UserGroupId &&
                    gc.UserContactId == dto.UserContactId
                );
            if (mapping == null) return NotFound("Contact not found in group");

            _context.UserGroupContacts.Remove(mapping);
            await _context.SaveChangesAsync();
            return Ok("Contact removed from group.");
        }


    }
}
