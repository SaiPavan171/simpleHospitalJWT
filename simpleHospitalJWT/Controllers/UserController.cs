using Microsoft.AspNetCore.Mvc;
using simpleHospitalJWT.Interface.IServices;
using simpleHospitalJWT.Models.DTOs;

namespace simpleHospitalJWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        protected readonly IUserService _service;
        public UserController(IUserService service)
        {
            _service = service;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(UserRegister register)
        {
            if (register == null) { return BadRequest(); }
            try
            {
                var response = await _service.Register(register);
                return Ok(response);
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLogin login)
        {
            try
            {
                var response = await _service.Login(login);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500,ex.Message);
            }
        }
    }
}
