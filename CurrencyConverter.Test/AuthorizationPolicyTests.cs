using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization;

namespace CurrencyConverter.Tests.Unit
{
    public sealed class AuthorizationPolicyTests
    {
        [Fact]
        public async Task PremiumRole_AllowsHistoricalAccess()
        {
            // Arrange
            var services = new ServiceCollection();

            services.AddLogging();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("CanReadHistorical",
                    policy => policy.RequireRole("premium"));
            });

            var serviceProvider = services.BuildServiceProvider();
            var authorizationService =
                serviceProvider.GetRequiredService<IAuthorizationService>();

            var user = new ClaimsPrincipal(
                new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.Role, "premium") },
                    "test"));

            // Act
            var result = await authorizationService
                .AuthorizeAsync(user, null, "CanReadHistorical");

            // Assert
            Assert.True(result.Succeeded);
        }
    }
}
