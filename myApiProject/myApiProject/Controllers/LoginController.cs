using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myApiProject.Models;
using myApiProject.Services;

namespace myApiProject.Controllers
{
 
    [ApiController]
    [Route("[controller]")]
    public class LoginController : Controller
    {
        private readonly MyApiContext _context;
        private readonly JwtService _jwtService;
        public LoginController(MyApiContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }


        [HttpPost]
        public IActionResult Login(LoginRequest request)
        {
            var user = _context.Users.FirstOrDefault(x =>
           x.EmailId == request.EmailId &&
           x.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new LoginResponse
                {
                    IsSuccess = false,
                    Message = "Invalid email or password"
                });
            }

            var token = _jwtService.GenerateToken(user.EmailId);

            return Ok(new LoginResponse
            {
                IsSuccess = true,
                Message = "Login successful",
                Token = token
            });
        }

   
    }
}
