using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]    //endpoint localhost:5001 
    public class MembersController(AppDbContext context) : ControllerBase
    {
        [HttpGet]

        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            var members = await context.users.ToListAsync();
            return members;
        }

        [HttpGet("{id}")]   //endpoint localhost:5001/api/members/boobalan1/
        public async Task<ActionResult<AppUser>> GetMember(string id)
        {
            var members = await context.users.FindAsync(id);
            if (members == null) return NotFound();
            return members;

        }

    }
}