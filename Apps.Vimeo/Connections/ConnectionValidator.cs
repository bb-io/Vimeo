using System.Net;
using Apps.Vimeo.Api;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Exceptions;
using RestSharp;

namespace Apps.Vimeo.Connections;

public class ConnectionValidator : IConnectionValidator
{
    public async ValueTask<ConnectionValidationResponse> ValidateConnection(
        IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProviders,
        CancellationToken cancellationToken)
    {
        try
        {
            using var client = new VimeoClient(authenticationCredentialsProviders);
            var request = new RestRequest("me").AddQueryParameter("fields", "uri");
            var response = await client.ExecuteAsync(request, cancellationToken);
            return ToValidationResponse(response.StatusCode);
        }
        catch (PluginMisconfigurationException exception)
        {
            return new() { IsValid = false, Message = exception.Message };
        }
    }

    internal static ConnectionValidationResponse ToValidationResponse(HttpStatusCode status) =>
        status == HttpStatusCode.Unauthorized
            ? new()
            {
                IsValid = false,
                Message = "Vimeo rejected the access token. Reconnect with OAuth or replace the personal access token."
            }
            : new() { IsValid = true };
}
