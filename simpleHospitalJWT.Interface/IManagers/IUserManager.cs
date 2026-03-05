using simpleHospitalJWT.Models.DTOs;

namespace simpleHospitalJWT.Interface.IManagers
{
    public interface IUserManager
    {
        Task<AuthResponse> Register(UserRegister register);
        Task<AuthResponse> Login(UserLogin login);

    }
}
