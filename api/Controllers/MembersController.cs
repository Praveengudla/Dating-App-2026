using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace API.Controllers
{
    [Route("api/[controller]")] // localhost:5001/api/memebers
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
/*      public ActionResult<IReadOnlyList<AppUser>>GetMembers()
        {
            var memebers = context.Users.ToList();
            return memebers;
        }
*/
        public async Task<ActionResult<IReadOnlyList<AppUser>>>GetMembers()
        {
            var memebers = await context.Users.ToListAsync();
            return memebers;
        }

        [HttpGet("{id}")] //localhost:5001/api/members/bob-id

/*        public ActionResult<AppUser>GetMember(string id)
        {
            var member = context.Users.Find(id);
            if (member == null) return NotFound();
            return member;
        }
 */
        public async Task< ActionResult<AppUser>>GetMember(string id)
        {
            var member = await context.Users.FindAsync(id);
            if (member == null) return NotFound();
            return member;
        }
    }
}