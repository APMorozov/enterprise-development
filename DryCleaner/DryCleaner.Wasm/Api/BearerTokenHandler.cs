using System.Net;
using System.Net.Http.Headers;
using DryCleaner.Wasm.Auth;

namespace DryCleaner.Wasm.Api;

public class BearerTokenHandler(ClientAuthenticationStateProvider authenticationStateProvider)
    : DelegatingHandler(new HttpClientHandler())
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = authenticationStateProvider.Token;
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized && token is not null)
            authenticationStateProvider.SignOut();

        return response;
    }
}
