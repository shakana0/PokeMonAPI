using Moq;
using Moq.Protected;
using System.Net;
using System.Text;
using System.Text.Json;

namespace PokemonExplorer.Tests.Mocks
{
    public static class MockHttpClient
    {
        public static HttpClient CreateMockHttpClient(object responseObject)
        {
            var json = JsonSerializer.Serialize(responseObject);
            var handler = new Mock<HttpMessageHandler>();

            handler
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });

            return new HttpClient(handler.Object)
            {
                BaseAddress = new Uri("https://pokeapi.co/api/v2/")
            };
        }

    }
}
