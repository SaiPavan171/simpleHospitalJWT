using Microsoft.IdentityModel.Tokens;
using simpleHospitalJWT.Interface.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace simpleHospitalJWT.Services
{
    public class TokenService:ITokenService
    {
        protected readonly IConfiguration _configuration;
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string TokenGenerator(string username, string role)
        {
            //reading the data from appsettings.Json
            var Key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            //creating security using the key
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));

            //creating the credentials based on securitykey and algorithm
            var credentials = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256) ;

            //claims contains the user data 
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,username),
                new Claim(ClaimTypes.Role, role)
            };

            //creating actual token here
            var token = new JwtSecurityToken
                (
                issuer:issuer,
                audience:audience,
                claims:claims,
                expires:DateTime.UtcNow.AddDays(1),
                signingCredentials:credentials
                );

            //returning token as string 
            return new JwtSecurityTokenHandler().WriteToken(token);
            


        }
    }
}
