using simpleHospitalJWT.Interface.IManagers;
using simpleHospitalJWT.Interface.IServices;
using simpleHospitalJWT.Models.DTOs;

namespace simpleHospitalJWT.Services
{
    public class UserService : IUserService
    {
        protected readonly IUserManager _userManager;
        public UserService(IUserManager userManager)
        {
            _userManager = userManager;
        }
        public async Task<AuthResponse> Register(UserRegister register)
        {
           return await _userManager.Register(register);
        }
        public async Task<AuthResponse> Login(UserLogin login)
        {
           return await _userManager.Login(login);

        }
    }
}
