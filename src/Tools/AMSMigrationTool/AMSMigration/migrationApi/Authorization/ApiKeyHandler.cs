using Microsoft.AspNetCore.Authorization;
using shared.Models;

namespace migrationApi.Authorization
{
    public class ApiKeyHandler(IHttpContextAccessor httpContextAccessor, IMigrationConfiguration configuration) : AuthorizationHandler<ApiKeyRequirement>
    {
        static readonly string _apiKeyHeaderName = "x-api-key";
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly string _apiKey = configuration.AUTH_API_KEY;

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, ApiKeyRequirement requirement)
        {

            string? userApiKey = _httpContextAccessor?.HttpContext?.Request.Headers[_apiKeyHeaderName].ToString();

            if (string.IsNullOrWhiteSpace(_apiKey) || string.IsNullOrWhiteSpace(userApiKey) || userApiKey != _apiKey)
            {
                context.Fail();
                return Task.CompletedTask;
            }

            context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
