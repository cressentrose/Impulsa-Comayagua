using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Impulsa_ComayaguaP.Models;
using Microsoft.IdentityModel.Tokens;

namespace Impulsa_ComayaguaP.Security
{
    public static class JwtHelper
    {
        private static string Key { get { return ConfigurationManager.AppSettings["Jwt:Key"]; } }
        private static string Issuer { get { return ConfigurationManager.AppSettings["Jwt:Issuer"]; } }
        private static string Audience { get { return ConfigurationManager.AppSettings["Jwt:Audience"]; } }
        private static int Minutos { get { return int.Parse(ConfigurationManager.AppSettings["Jwt:ExpireMinutes"]); } }

        private static SymmetricSecurityKey LlaveFirma
        {
            get { return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)); }
        }

        public static string GenerarToken(Credencial c, out DateTime expira)
        {
            expira = DateTime.UtcNow.AddMinutes(Minutos);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, c.Id.ToString()),
                new Claim(ClaimTypes.Name, c.CorreoElectronico),
                new Claim(ClaimTypes.Role, c.Rol),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expira,
                signingCredentials: new SigningCredentials(LlaveFirma, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static ClaimsPrincipal ValidarToken(string token)
        {
            var parametros = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = LlaveFirma,
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                ValidateIssuer = true,
                ValidIssuer = Issuer,
                ValidateAudience = true,
                ValidAudience = Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            };

            SecurityToken validado;
            return new JwtSecurityTokenHandler().ValidateToken(token, parametros, out validado);
        }
    }
}
