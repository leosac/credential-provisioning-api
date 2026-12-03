using Leosac.CredentialProvisioning.Server.Contracts.Models;
using Refit;

namespace Leosac.CredentialProvisioning.API
{
    public interface IAuthenticationAPI
    {
        [Post("/User/Authenticate")]
        Task<AuthenticationToken> Authenticate(AuthenticateWithUserPwdRequest request);

        [Post("/User/BeginAuthentication")]
        Task<BeginAuthenticationResponse> BeginAuthentication(AuthenticateWithUserPwdRequest request);

        [Post("/User/CompleteAuthentication")]
        Task<AuthenticationToken> CompleteAuthentication(CompleteAuthenticationRequest request);

        [Post("/User/SendEmailOtpChallenge")]
        Task SendEmailOtpChallenge(AuthenticationChallengeRequest request);

        [Headers("Authorization: Bearer")]
        [Post("/User/ChangePassword")]
        Task ChangePassword(string oldPassword, string newPassword);
    }
}
