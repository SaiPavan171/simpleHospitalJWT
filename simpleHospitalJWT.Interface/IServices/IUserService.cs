using simpleHospitalJWT.Models.DTOs;

namespace simpleHospitalJWT.Interface.IServices
{
    public interface IUserService
    {
        Task<AuthResponse> Register(UserRegister register);
        Task<AuthResponse> Login(UserLogin login);
    }
}
