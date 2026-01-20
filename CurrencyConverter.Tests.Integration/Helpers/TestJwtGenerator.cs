using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CurrencyConverter.Tests.Integration.Helpers
{
    internal static class TestJwtGenerator
    {
        private const string Issuer = "currency-auth";
        private const string Audience = "currency-api";
        private const string SigningKey = "SUPER_SECRET_SIGNING_KEY_FOR_TEST_1234567890";

        public static string Generate(
            string role,
            string clientId = "test-client")
        {
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, clientId),
            new Claim("client_id", clientId),
            new Claim("role", role)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(SigningKey));

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Convenience helpers
        public static string Basic() => Generate("basic");
        public static string Standard() => Generate("standard");
        public static string Premium() => Generate("premium");
    }

}
