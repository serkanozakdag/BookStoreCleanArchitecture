using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Common.Interfaces.EfCore;
using BookStore.Application.DataTransferObjects;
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

        public async Task<TokenDto> CraeteTokenAsync()
        {
            var signinCredentials = GetSignCredentials();
            var tokenOptions = await GenereteTokenOptionsAsync(signinCredentials);
            var refreshToken = GenerateRefreshToken();// refresh token üretilir.

            await _authService.CreateRefreshTokenAsync(refreshToken); //Refresh token db insert. ComandHandler sınıflarında _user field'ı setlendi.

            var accessToken = new JwtSecurityTokenHandler()
                .WriteToken(tokenOptions);

            return new TokenDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        public string GetIdentityName(string accessToken)
        {
            var principal = GetPrincipalFromExpiredToken(accessToken);
            return principal.Identity.Name;
        }


        private async Task<JwtSecurityToken> GenereteTokenOptionsAsync(SigningCredentials signinCredentials)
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

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);

            }
        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var jwtSetting = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSetting["secretKey"];

            var tokenValidateParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSetting["validIssuer"],
                ValidAudience = jwtSetting["validAudience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken;
            var principal = tokenHandler.ValidateToken(token, tokenValidateParameters, out securityToken);
            var jwtSecurityToken = securityToken as JwtSecurityToken;

            if (jwtSecurityToken is null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token.");
            }

            return principal;

        }


    }
}
