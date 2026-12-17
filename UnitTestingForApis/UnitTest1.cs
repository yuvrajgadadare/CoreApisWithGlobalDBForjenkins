using Microsoft.AspNetCore.Mvc.Testing;

namespace UnitTestingForApis
{
    public class UnitTest1
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient client;
        public UnitTest1()
        {
            _factory = new WebApplicationFactory<Program>();
            client = _factory.CreateClient();
        }
        [Fact]
        public async Task Test1()
        {
            var response = await client.GetAsync("/api/Student/all");
            var statusCode = (int)response.StatusCode;
            Assert.Equal(200, statusCode);
        }
        [Fact]
        public async Task Test2()
        {
            var response = await client.GetAsync("/api/Student/byid/16978876");
            var statusCode = (int)response.StatusCode;
            Assert.Equal(200, statusCode);
        }
    }
}
