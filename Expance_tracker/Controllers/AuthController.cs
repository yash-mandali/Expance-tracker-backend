using Expance_tracker.DTOs;
using Expance_tracker.Models;
using Expance_tracker.Repository.IRepositories;
using Expance_tracker.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Expance_tracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authrepo;
        private readonly JwtTokenService _jwtToken;

        public AuthController(IAuthRepository authrepo, JwtTokenService jwtToken)
        {
            _authrepo = authrepo;
            _jwtToken = jwtToken;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> register(Register register)
        {
            try 
            {
                var userId = await _authrepo.RegisterUserAsync(register);
                return Ok(new { message = "User Register succesfully", userId = userId });
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = "Registration failed", error = ex.Message });
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> LoginUser(LoginDTO loginuser)
        {
            try 
            {
                var user = await _authrepo.LoginUser(loginuser);

                if (user == null)
                    return Unauthorized(new { message = "Invalid email or password" });

                var response = new LoginResponseDto
                {
                    UserId = user.UserId,
                    Email = user.Email
                };

                var Token = _jwtToken.GenerateJwtToken(response);

                return Ok(new { message = "Login successful", token = Token, userId = user.UserId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "login failed", error = ex.Message });
            }
        }

        [HttpGet("getUserProfileData")]
        public async Task<IActionResult> getUserData(int id)
        {
            try
            {
                var rowsAffected = await _authrepo.getUserProfile(id);

                if (rowsAffected == null)
                {
                    return NotFound(new { message = "data not found" });
                }

                return Ok(rowsAffected);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error", error = ex.Message });
            }
        }
    }
}
