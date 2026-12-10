using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Authorization;

namespace Frontend_bruktbors.Client.Services;

// Legger på "Authorization: Bearer <token>" hvis brukeren er innlogget
public class TokenHandler(AuthenticationStateProvider auth) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        AuthenticationState state = await auth.GetAuthenticationStateAsync();
        string? token = state.User.FindFirst("access_token")?.Value;

        if (token != null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
