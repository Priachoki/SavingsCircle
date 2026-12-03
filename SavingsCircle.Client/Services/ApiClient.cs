using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SavingsCircle.Client.Models;

namespace SavingsCircle.Client.Services;

// Who is logged in. Kept in memory only, so refreshing the page logs you out.
public class AuthState
{
    public string? Token { get; private set; }
    public string? FullName { get; private set; }
    public bool IsLoggedIn => Token != null;

    public void LogIn(AuthResponse response)
    {
        Token = response.Token;
        FullName = response.FullName;
    }

    public void LogOut()
    {
        Token = null;
        FullName = null;
    }
}

// An error from the API, carrying the message from its ProblemDetails body
public class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

// Every call to the Savings Circle API goes through this one class
public class ApiClient(HttpClient http, AuthState auth)
{
    public async Task LoginAsync(string email, string password)
    {
        var response = await SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", new { email, password });
        auth.LogIn(response);
    }

    public Task<List<GroupSummary>> GetGroupsAsync() =>
        SendAsync<List<GroupSummary>>(HttpMethod.Get, "api/groups");

    public Task<GroupDetail> GetGroupAsync(int groupId) =>
        SendAsync<GroupDetail>(HttpMethod.Get, $"api/groups/{groupId}");

    // Returns null when there is no current round (group not started, or finished)
    public async Task<RoundStatus?> GetCurrentRoundAsync(int groupId)
    {
        try
        {
            return await SendAsync<RoundStatus>(HttpMethod.Get, $"api/groups/{groupId}/rounds/current");
        }
        catch (ApiException ex) when (ex.StatusCode == 404)
        {
            return null;
        }
    }

    public async Task RecordPaymentAsync(int roundId, int membershipId, decimal amount)
    {
        using var _ = await SendRawAsync(HttpMethod.Post, $"api/rounds/{roundId}/contributions", new { membershipId, amount });
    }

    public Task<PayoutResult> PayOutAsync(int roundId) =>
        SendAsync<PayoutResult>(HttpMethod.Post, $"api/rounds/{roundId}/payout");

    public Task<InvitationPreview> PreviewInvitationAsync(string token) =>
        SendAsync<InvitationPreview>(HttpMethod.Get, $"api/invitations/{Uri.EscapeDataString(token)}");

    public Task<JoinResult> AcceptInvitationAsync(string token) =>
        SendAsync<JoinResult>(HttpMethod.Post, $"api/invitations/{Uri.EscapeDataString(token)}/accept");

    private async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        using var response = await SendRawAsync(method, url, body);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    // Adds the token, sends the request, and turns API errors into ApiException
    private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string url, object? body)
    {
        using var request = new HttpRequestMessage(method, url);
        if (auth.Token != null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        if (body != null)
            request.Content = JsonContent.Create(body);

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(0, "Couldn't reach the API. If it's on Azure it may be waking up - try again in a moment.");
        }

        if (response.IsSuccessStatusCode) return response;

        // Token expired - log out so the user can log in again
        if (response.StatusCode == HttpStatusCode.Unauthorized && auth.IsLoggedIn)
            auth.LogOut();

        var message = await ReadProblemAsync(response);
        var status = (int)response.StatusCode;
        response.Dispose();
        throw new ApiException(status, message);
    }

    // The API sends errors as ProblemDetails - show its "detail" message
    private static async Task<string> ReadProblemAsync(HttpResponseMessage response)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<Problem>();
            if (!string.IsNullOrWhiteSpace(problem?.Detail)) return problem.Detail;
            if (!string.IsNullOrWhiteSpace(problem?.Title)) return problem.Title;
        }
        catch
        {
            // body wasn't JSON - fall through to the general message
        }
        return $"Something went wrong ({(int)response.StatusCode}).";
    }

    private class Problem
    {
        public string? Title { get; set; }
        public string? Detail { get; set; }
    }
}