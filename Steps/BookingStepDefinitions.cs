using RestSharp;
using TechTalk.SpecFlow;
using NUnit.Framework;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace RestApiTests.SpecFlow.Steps
{
    [Binding]
    [Scope(Tag = "booking")]
    [Scope(Tag = "auth")]
    public class BookingStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private RestClient client;
        private RestRequest request;
        private RestResponse response;
        private string endpoint;

        public BookingStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"the endpoint is ""(.*)""")]
        public void GivenTheEndpointIs(string url)
        {
            if (url.EndsWith("{id}"))
            {
                url = url.Replace("{id}", _scenarioContext["bookingId"].ToString());
            }
            endpoint = url;
            client = new RestClient(endpoint);
        }

        [When(@"I send a POST request with the following data:")]
        public void WhenISendAPOSTRequestWithTheFollowingData(string body)
        {
            request = new RestRequest("", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            response = client.Execute(request);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var json = JObject.Parse(response.Content);
                if (json.ContainsKey("bookingid"))
                {
                    _scenarioContext["bookingId"] = json["bookingid"].Value<int>();
                }
            }
        }

        [When(@"I send a GET request")]
        public void WhenISendAGETRequest()
        {
            request = new RestRequest("", Method.Get);
            request.AddHeader("Accept", "application/json");
            response = client.Execute(request);
        }

        [When(@"I send a PUT request with the following data:")]
        public void WhenISendAPUTRequestWithTheFollowingData(string body)
        {
            request = new RestRequest("", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", "token=" + _scenarioContext["token"]);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            response = client.Execute(request);
        }

        [When(@"I send a DELETE request")]
        public void WhenISendADELETERequest()
        {
            request = new RestRequest("", Method.Delete);
            request.AddHeader("Cookie", "token=" + _scenarioContext["token"]);
            response = client.Execute(request);
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.AreEqual(statusCode, (int)response.StatusCode);
        }

        [Then(@"the response should contain the booking details")]
        public void ThenTheResponseShouldContainTheBookingDetails()
        {
            Assert.IsNotEmpty(response.Content);
        }

        [Then(@"the response should contain the updated booking details")]
        public void ThenTheResponseShouldContainTheUpdatedBookingDetails()
        {
            Assert.IsNotEmpty(response.Content);
        }

        [Then(@"the response should contain an auth token")]
        public void ThenTheResponseShouldContainAnAuthToken()
        {
            var json = JObject.Parse(response.Content);
            Assert.IsTrue(json.ContainsKey("token"));
            _scenarioContext["token"] = json["token"].Value<string>();
        }
    }
}
