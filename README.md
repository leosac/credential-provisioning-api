# Credential Provisioning API

A .NET client library containing Refit interfaces for the Leosac Credential Provisioning server. It provides APIs for authentication, server information, credential keys and templates, production sets, and production tokens. Models are supplied by the Core and Server.Contracts packages.

## Installation

```sh
dotnet add package Leosac.CredentialProvisioning.API
```

The package targets .NET 8, .NET 10, and .NET Framework 4.8 (the .NET Framework target is built on Windows).

## Authentication

Create a Refit client with the server's `api` URL as its base address. Replace the example URL and credentials with your server and user credentials.

```csharp
using Leosac.CredentialProvisioning.API;
using Leosac.CredentialProvisioning.Server.Contracts.Models;
using Refit;

var authentication = RestService.For<IAuthenticationAPI>("https://example.com/api");
var result = await authentication.BeginAuthentication(new AuthenticateWithUserPwdRequest
{
	UserName = userName,
	Password = password
});

AuthenticationToken token;
if (!result.RequiresTwoFactor)
{
	token = result.Token;
}
else
{
	// Ask the user to select one of result.Methods and provide a code.
	// If the selected method is TwoFactorMethods.Email, request a code first:
	// await authentication.SendEmailOtpChallenge(new AuthenticationChallengeRequest
	// {
	//     Challenge = result.Challenge
	// });
	token = await authentication.CompleteAuthentication(new CompleteAuthenticationRequest
	{
		Challenge = result.Challenge,
		Method = selectedMethod,
		Code = code
	});
}
```

The challenge expires at `ExpiresAt`. Available method names are defined by `TwoFactorMethods`; recovery codes can also be used when offered. Handle Refit's `ApiException` for unsuccessful requests, including expired challenges and invalid codes. Keep credentials, challenges, codes, and tokens secure. `Authenticate` remains available for the existing single-request login flow.

## OAuth2 and OpenID Connect

The server optionally supports OAuth2 when `Features.EnableOAuth2` is enabled. Use a suitable OAuth2/OIDC client library in your application to handle the protocol and obtain access tokens; the Refit interfaces in this package do not implement OAuth2 flows.

The server exposes these endpoints relative to its root URL:

- Authorization: `/api/connect/authorize`
- Token: `/api/connect/token`

The server supports the client credentials flow for machine-to-machine access and the authorization code flow for user sign-in. Authorization code requests require PKCE. Configure a client registered with the server and use its permitted grant types and scopes. Protect client secrets and use HTTPS.

## Authenticated requests

The interfaces for protected endpoints declare a bearer authorization header. Supply the returned `token.TokenValue`, or an OAuth2 access token, using Refit's authorization support or `JWTAuthHeaderHandler` with an implementation of `IAuthTokenStore`. Configure each client with the appropriate controller URL, for example `https://example.com/api/ProductionSet` for `IProductionSetAPI`. The handler adds the stored token to requests; it does not refresh tokens automatically.

## License

This library is licensed under the [GNU Affero General Public License v3.0 only](LICENSE).
