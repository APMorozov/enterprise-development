using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace DryCleaner.Wasm.Auth;

public class ClientAuthenticationStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal _user = new(new ClaimsIdentity());

    public string? Token { get; private set; }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(_user));

    public void SignIn(string username, string token)
    {
        Token = token;
        _user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, username)], "Bearer"));
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void SignOut()
    {
        Token = null;
        _user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
