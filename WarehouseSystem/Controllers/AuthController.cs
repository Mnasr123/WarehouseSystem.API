using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using WarehouseSystem.API.Services;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class AuthController(AppDbContext dbContext,JwtServices jwtServices) : ControllerBase
    {
        private readonly AppDbContext dbContext = dbContext;
        private readonly JwtServices jwtServices = jwtServices;

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            //var PasswordHash = BCrypt.Net.BCrypt.HashPassword("123");
            var check = await dbContext.Set<User>().SingleOrDefaultAsync(a => a.Username == loginDTO.Username);
            if (check == null || !BCrypt.Net.BCrypt.Verify(loginDTO.Password, check.Password))
            {
                return Unauthorized("Invalid username or password");

            }
           
              var token= jwtServices.Generatetoken(check);
                return Ok(new
                {
           
                    message = "Welcome",
                    token,
                    user =  check.Username,
                    Role= check.Role 

                });
        }



        [HttpPost]
        [Route("Register")]
        //[Authorize]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {

            ArgumentNullException.ThrowIfNull(registerDTO);

            var check=await dbContext.Set<User>().SingleOrDefaultAsync(a=>a.Username==registerDTO.Username);
            if (check != null)
                return BadRequest("Username already exists.");

            if(string.IsNullOrWhiteSpace(registerDTO.Password) || registerDTO.Password.Length<3)
                return BadRequest("Password must be at least 3 characters long.");

            if(!registerDTO.Password.Any(char.IsDigit)||!registerDTO.Password.Any(char.IsUpper))
                return BadRequest("Password must contain at least one uppercase letter and one number.");

            var user = new User
            {
                Username = registerDTO.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password),
                Role = registerDTO.Role
            };
              dbContext.Set<User>().Add(user);
           await dbContext.SaveChangesAsync();
            return Ok(new { message = "User registered successfully." });
        }



        [HttpGet]
        [Route("GetUser")]
    
        public async Task<IActionResult> GetUser()
        {

            var users = await dbContext.Set<User>().ToListAsync();

            return Ok(users);

        }


        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(RegisterDTO registerDTO,int id)
        {
            var checkuser =await dbContext.Set<User>().FindAsync(id);
             
            if (checkuser == null) return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? User.FindFirst("sub")?.Value
               ?? User.FindFirst("user_id")?.Value;

            var useradmin = dbContext.Set<User>().Find(Convert.ToInt32(userId));

           
            var allowedRoles = new[] { "Admin", "SuperAdmin" };
            if (allowedRoles.Contains(registerDTO.Role))
            {
                if (useradmin == null || !useradmin.Role.Contains("Admin")&& !useradmin.Role.Contains("SuperAdmin"))
                 return Unauthorized();
              
            }
         
            if (!string.IsNullOrEmpty(registerDTO.Username))
            {
                 var username =await dbContext.Set<User>().SingleOrDefaultAsync(a=>a.Username == registerDTO.Username&&a.Id!= id);
                if (username != null) return BadRequest(new { message = "Username already taken." });
                checkuser.Username = registerDTO.Username;
            }
            else return BadRequest("UserName Empty");


 
            if (string.IsNullOrWhiteSpace(registerDTO.Password)||registerDTO.Password.Length< 3 ||
           !registerDTO.Password.Any(char.IsUpper) || !registerDTO.Password.Any(char.IsDigit))
                return BadRequest("Password must be at least 3 characters and contain an uppercase letter and a number.");


            checkuser.Password = BCrypt.Net.BCrypt.HashPassword(registerDTO.Password);
            

            checkuser.Role= registerDTO.Role;

            dbContext.Set<User>().Update(checkuser);
            await dbContext.SaveChangesAsync();
            return Ok("User updated successfully.");

        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var checkuser =await dbContext.Set<User>().SingleOrDefaultAsync(a=>a.Id== id);

            if (checkuser == null) return NotFound();

            dbContext.Set<User>().Remove(checkuser);
            await dbContext.SaveChangesAsync();
            return Ok("User deleted successfully.");

        }


    }
}
