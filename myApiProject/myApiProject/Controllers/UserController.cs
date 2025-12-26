using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myApiProject.Models;

namespace myApiProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {

        private readonly MyApiContext _context;
        public UserController(MyApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
           var UserById=await _context.Users.FindAsync(id);
            if (UserById == null)
            {
                return NotFound();
            }
            return  UserById;
        }
        [HttpPost]
        public async Task<ActionResult<User>> saveUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(user);
        }


        [HttpPut]
        public async Task<ActionResult> Put([FromBody] User UserChanges)
        {
            if (UserChanges == null)
            {
                return NotFound("user value not found");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Update(UserChanges);
            _context.SaveChanges();
            return Ok(UserChanges);

        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int Id)
        {
            if (Id == null)
            {
                return NotFound("user value not found");
            }
            var userTobeDeleted=await _context.Users.FindAsync(Id);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Remove(userTobeDeleted);
            _context.SaveChanges();
            return Ok(userTobeDeleted);

        }

    }
}
