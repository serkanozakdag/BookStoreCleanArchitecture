using System.IdentityModel.Tokens.Jwt;
using System.Text;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BookStore.Infrastructure.Identity
{
    public class TokenManager : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        public TokenManager(IConfiguration configuration, IAuthService authService)
        {
            _configuration = configuration;
            _authService = authService;
        }

        public async Task<string> CraeteTokenAsync()
        {
            var signinCredentials = GetSignCredentials();
            var tokenOptions = await GenereteTokenOptions(signinCredentials);

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }

        private async Task<JwtSecurityToken> GenereteTokenOptions(SigningCredentials signinCredentials)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var tokenOptions = new JwtSecurityToken(
                issuer: jwtSettings["validIssuer"],
                audience: jwtSettings["validAudience"],
                claims: await _authService.GetClaimsAsync(),
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["expires"])),
                signingCredentials: signinCredentials);

            return tokenOptions;
        }

        private SigningCredentials GetSignCredentials()
        {
            var jwtSetting = _configuration.GetSection("JwtSettings");

            var key = Encoding.UTF8.GetBytes(jwtSetting["secretKey"]);
            var secret = new SymmetricSecurityKey(key);

            return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }
    }
}
