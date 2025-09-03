using PozitifSozluk.Business.Abstract;
using PozitifSozluk.Models.Configurations;
using PozitifSozluk.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PozitifSozluk.Business.Concrete
{
    public class TokenService : ITokenService
    {
        private readonly JwtAyarlari _jwtAyarlari;

        public TokenService(IOptions<JwtAyarlari> jwtAyarlari)
        {
            _jwtAyarlari = jwtAyarlari.Value;
        }

        public string CreateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtAyarlari.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _jwtAyarlari.Issuer,
                _jwtAyarlari.Audience,
                claims,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}