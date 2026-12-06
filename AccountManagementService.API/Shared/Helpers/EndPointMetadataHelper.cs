using AccountManagementService.API.Shared.Attributes;
using Microsoft.AspNetCore.Http.Features;

namespace AccountManagementService.API.Shared.Helpers
{
    public static class EndPointMetadataHelper
    {
        public static (bool IsRequired, string[] AllowedClients) GetApiKeySettings(HttpContext context)
        {
            var endpoint = context.Features.Get<IEndpointFeature>()?.Endpoint;
            var attribute = endpoint?.Metadata.GetMetadata<RequireApiKeyAttribute>();

            return attribute is null
                ? (false, Array.Empty<string>())
                : (true, attribute.AllowedClients);
        }
    }
}
