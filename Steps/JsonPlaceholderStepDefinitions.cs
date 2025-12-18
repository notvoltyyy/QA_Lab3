using RestSharp;
using TechTalk.SpecFlow;
using NUnit.Framework;

namespace RestApiTests.SpecFlow.Steps
{
    [Binding]
    [Scope(Tag = "posts")]
    public class JsonPlaceholderStepDefinitions
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;
        private string endpoint;

        [Given(@"the endpoint is ""(.*)""")]
        public void GivenTheEndpointIs(string url)
        {
            endpoint = url;
            client = new RestClient(endpoint);
        }

        [When(@"I send a POST request with the following data:")]
        public void WhenISendAPOSTRequestWithTheFollowingData(string body)
        {
            request = new RestRequest("", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            response = client.Execute(request);
        }

        [When(@"I send a GET request")]
        public void WhenISendAGETRequest()
        {
            request = new RestRequest("", Method.Get);
            response = client.Execute(request);
        }

        [When(@"I send a PUT request with the following data:")]
        public void WhenISendAPUTRequestWithTheFollowingData(string body)
        {
            request = new RestRequest("", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            response = client.Execute(request);
        }

        [When(@"I send a DELETE request")]
        public void WhenISendADELETERequest()
        {
            request = new RestRequest("", Method.Delete);
            response = client.Execute(request);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.AreEqual(statusCode, (int)response.StatusCode);
        }
    }
}
