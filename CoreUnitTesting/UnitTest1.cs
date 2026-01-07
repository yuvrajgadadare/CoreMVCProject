using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using NuGet.ContentModel;
using System.Threading.Tasks;

namespace CoreUnitTesting
{
    public class UnitTest1:IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient client;
        public UnitTest1()
        {
            _factory=new WebApplicationFactory<Program>();
            client = _factory.CreateClient();
        }
        [Fact(Skip ="Skipped this test")]
        public async Task Test1()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/City/Index");
            int code = (int)response.StatusCode;
            Assert.Equal(200, code);

        }
        //[Theory]
        //[InlineData("/")]
        //[InlineData("/Home")]
        //[InlineData("/Home/Privacy")]
        //[InlineData("/City")]
        //[InlineData("/City/Demo")]
        //public async Task TestPages(string url)
        //{
        //    var client = _factory.CreateClient();
        //    var response = await client.GetAsync(url);
        //    int code = (int)response.StatusCode;
        //    Assert.Equal(200, code);
        //}
        [Theory]
        [InlineData("Pune")]
        [InlineData("Mumbai")]
        [InlineData("Patana")]
        [InlineData("Nashik")]
        [InlineData("Delhi")]
        [InlineData("Solapur")]
        public async Task TestCities(string city)
        {
            var response = await client.GetAsync("/City/Index");
            var pageContent=await response.Content.ReadAsStringAsync();
            var contentString = pageContent.ToString();
            Assert.Contains(city, contentString);
        }
    }
}