using AutoMapper;
using simpleHospitalJWT.DataAccess.Entities;
using simpleHospitalJWT.Interface.IManagers;
using simpleHospitalJWT.Interface.IRepositries;
using simpleHospitalJWT.Interface.IServices;
using simpleHospitalJWT.Models.DTOs;

namespace simpleHospitalJWT.Managers
{
    public class UserManager:IUserManager
    {
        protected readonly IMapper _mapper;
        protected readonly IGenericRepository<User> _repo;
        protected readonly ITokenService _tokenService;
        public UserManager(IMapper mapper, IGenericRepository<User> repo,ITokenService tokenservice)
        {
            _mapper = mapper; _repo = repo; _tokenService = tokenservice;
        }

       public async  Task<AuthResponse> Register(UserRegister register)
       {
            var users = await _repo.FindAsync(a => a.Name == register.UserName);
            var user = users.FirstOrDefault();
            if (user != null)
            {
                throw new InvalidOperationException("User Already Presented!");
            }
            var newuser = _mapper.Map<User>(register);
            newuser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(register.Password);
            await _repo.AddAsync(newuser);
            await _repo.SaveChangesAsync();
            var token = _tokenService.TokenGenerator(register.UserName, register.Role);
            return new AuthResponse { Token = token ,UserName = register.UserName,Role = register.Role};
       }
        public async Task<AuthResponse> Login(UserLogin login)
        {
            var users =await  _repo.FindAsync(a=>a.Name ==  login.UserName)    ;
            var user = users.FirstOrDefault();
            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash)) { return null; }
            var token = _tokenService.TokenGenerator(user.Name, user.Role);
            return new AuthResponse
            {
                Token = token,
                UserName = user.Name,
                Role = user.Role
            };

        }
    }
}
