using Moq;
using Moq.Protected;
using System.Net;
using System.Text;
using System.Text.Json;

namespace PokemonExplorer.Tests.Mocks
{
    public static class MockHttpClient
    {
        public static HttpClient CreateMockHttpClient(HttpStatusCode statusCode = HttpStatusCode.OK, object? responseObject = null)
        {
            string content;

            if (responseObject is string str)
            {
                content = str;
            }
            else if (responseObject != null)
            {
                content = JsonSerializer.Serialize(responseObject);
            }
            else
            {
                content = string.Empty;
            }

            var handler = new Mock<HttpMessageHandler>();

            handler
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = statusCode,
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                });

            return new HttpClient(handler.Object)
            {
                BaseAddress = new Uri("https://pokeapi.co/api/v2/")
            };
        }

    }
}
