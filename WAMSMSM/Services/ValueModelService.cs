using System.Net.Http.Json;
using System.Text.Json;
using SharedKernel;
using WAMSMSM.Models;

namespace WAMSMSM.Services;

public class ValueModelService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ValueModelService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<(bool Success, ProblemDetails? ProblemDetails)> SubmitValueModelAsync(ValueModel model)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/values", model);

            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            // Handle Bad Request (400) validation errors
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>(_jsonOptions);
                if (problemDetails != null)
                {
                    return (false, problemDetails);
                }
            }

            // Handle other problem+json responses
            if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
            {
                var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>(_jsonOptions);
                return (false, problemDetails);
            }

            return (false, new ProblemDetails
            {
                Title = "Error",
                Detail = $"Server returned status code: {response.StatusCode}",
                Status = (int)response.StatusCode
            });
        }
        catch (Exception ex)
        {
            return (false, new ProblemDetails
            {
                Title = "Connection Error",
                Detail = ex.Message,
                Status = 0
            });
        }
    }
}
