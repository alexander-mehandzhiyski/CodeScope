using System.Text.Json;

namespace CodeScope.Blazor.Services
{
    public class AnalysisApiService
    {
        private readonly IHttpClientFactory httpClientFactory;

        public AnalysisApiService(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        public async Task<JsonElement> GetAnalysesAsync()
        {
            var client = httpClientFactory.CreateClient("CodeScopeAPI");

            var response = await client.GetAsync("api/Analysis");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<JsonElement>();
        }

        public async Task<JsonElement> AnalyzeCodeAsync(string sourceCode)
        {
            var client = httpClientFactory.CreateClient("CodeScopeAPI");

            var request = new
            {
                SourceCode = sourceCode
            };

            var response = await client.PostAsJsonAsync("api/Analysis", request);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<JsonElement>();
        }

        public async Task<JsonElement> GetAnalysisByIdAsync(Guid id)
        {
            var client = httpClientFactory.CreateClient("CodeScopeAPI");

            var response = await client.GetAsync($"api/Analysis/{id}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<JsonElement>();
        }

        public async Task<JsonElement> DeleteAnalysisAsync(Guid id)
        {
            var client = httpClientFactory.CreateClient("CodeScopeAPI");

            var response = await client.DeleteAsync($"api/Analysis/{id}");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<JsonElement>();
        }
    }
}
