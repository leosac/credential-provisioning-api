using System.Net;
using Leosac.CredentialProvisioning.API;

namespace CredentialProvisioning.API.Tests;

[TestClass]
public sealed class JWTAuthHeaderHandlerTests
{
    [TestMethod]
    public async Task SendAsync_UsesCurrentTokenForEachRequest()
    {
        var store = new TestTokenStore();
        var capture = new CaptureHandler();
        using var handler = new JWTAuthHeaderHandler(store) { InnerHandler = capture };
        using var client = new HttpClient(handler);

        store.SetToken("first-token");
        using var firstResponse = await client.GetAsync("https://example.test/first");
        store.SetToken("second-token");
        using var secondResponse = await client.GetAsync("https://example.test/second");

        Assert.AreEqual(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, secondResponse.StatusCode);
        CollectionAssert.AreEqual(new[] { "Bearer first-token", "Bearer second-token" }, capture.AuthorizationHeaders);
    }

    [TestMethod]
    public void Constructor_RejectsNullTokenStore()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new JWTAuthHeaderHandler(null!));
    }

    private sealed class TestTokenStore : IAuthTokenStore
    {
        private string token = string.Empty;

        public Task<string> GetToken() => Task.FromResult(token);
        public void SetToken(string value) => token = value;
        public void ClearToken() => token = string.Empty;
    }

    private sealed class CaptureHandler : HttpMessageHandler
    {
        public List<string> AuthorizationHeaders { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            AuthorizationHeaders.Add(request.Headers.Authorization?.ToString() ?? string.Empty);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
