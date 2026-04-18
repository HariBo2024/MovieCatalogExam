using System.Net;
using RestSharp;
using RestSharp.Authenticators;
using System.Text.Json;
using MovieCatalog.Models;

namespace MovieCatalog.Tests
{
    [TestFixture]
    public class MovieApiTests
    {
        private RestClient client;
        private static string lastCreatedMovieId;

        [OneTimeSetUp]
        public void Setup()
        {
            var options = new RestClientOptions("http://144.91.123.158:5000");
            client = new RestClient(options);

            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
            email = "haricokumus@gmail.com",
            password = "hari87"
            });

            var loginResponse = client.Execute(loginRequest);

            if (loginResponse.StatusCode != HttpStatusCode.OK)
            {
                Assert.Fail("Грешка при вход! Провери имейла и паролата.");
            }

            var responseData = JsonSerializer.Deserialize<JsonElement>(loginResponse.Content);
            string token = responseData.GetProperty("accessToken").GetString();

            options.Authenticator = new JwtAuthenticator(token);
            client = new RestClient(options);
        }

        [Test, Order(1)]
        public void Test_CreateMovie_WithRequiredFields()
        {
            var request = new RestRequest("/api/Movie/Create", Method.Post);
            request.AddJsonBody(new
            {
                title = "Exam Movie Title",
                description = "Exam Movie Description"
            });

            var response = client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK)); // [cite: 53]
            Assert.That(response.Data.Movie, Is.Not.Null); // [cite: 54]
            Assert.That(response.Data.Movie.Id, Is.Not.Null.Or.Empty); // [cite: 55]
            Assert.That(response.Data.Msg, Is.EqualTo("Movie created successfully!")); // [cite: 56]

            lastCreatedMovieId = response.Data.Movie.Id; // Запазваме ID за следващите тестове [cite: 57]
        }

        [Test, Order(2)]
        public void Test_EditMovie_ShouldWork()
        {
            var request = new RestRequest($"/api/Movie/Edit?movieId={lastCreatedMovieId}", Method.Put);
            request.AddJsonBody(new
            {
                title = "Updated Title",
                description = "Updated Description"
            });

            var response = client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK)); // [cite: 59]
            Assert.That(response.Data.Msg, Is.EqualTo("Movie edited successfully!")); // [cite: 60]
        }

        [Test, Order(3)]
        public void Test_GetAllMovies()
        {
            var request = new RestRequest("/api/Catalog/All", Method.Get);
            var response = client.Execute<List<MovieDto>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK)); // [cite: 63]
            Assert.That(response.Data, Is.Not.Empty); // [cite: 64]
        }

        [Test, Order(4)]
        public void Test_DeleteMovie()
        {
            var request = new RestRequest($"/api/Movie/Delete?movieId={lastCreatedMovieId}", Method.Delete);
            var response = client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK)); // [cite: 66]
            Assert.That(response.Data.Msg, Is.EqualTo("Movie deleted successfully!")); // [cite: 67]
        }

        [Test, Order(5)]
        public void Test_CreateMovie_MissingFields()
        {
            var request = new RestRequest("/api/Movie/Create", Method.Post);
            request.AddJsonBody(new { title = "" }); // Missing required description [cite: 69]

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // [cite: 71]
        }

        [Test, Order(6)]
        public void Test_EditNonExistingMovie()
        {
            var request = new RestRequest("/api/Movie/Edit?movieId=non_existing", Method.Put);
            request.AddJsonBody(new { title = "X", description = "Y" });

            var response = client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // [cite: 73]
            Assert.That(response.Data.Msg, Is.EqualTo("Unable to edit the movie! Check the movieId parameter or user verification!")); // [cite: 74]
        }

        [Test, Order(7)]
        public void Test_DeleteNonExistingMovie()
        {
            var request = new RestRequest("/api/Movie/Delete?movieId=non_existing", Method.Delete);
            var response = client.Execute<ApiResponseDto>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest)); // [cite: 76]
            Assert.That(response.Data.Msg, Is.EqualTo("Unable to delete the movie! Check the movieId parameter or user verification!")); // [cite: 77]
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            this.client?.Dispose();
        }
    }
}