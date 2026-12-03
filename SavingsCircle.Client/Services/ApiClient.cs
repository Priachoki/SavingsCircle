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
    public string? Email { get; private set; }
    public int UserId { get; private set; }
    public bool IsLoggedIn => Token != null;

    public void LogIn(AuthResponse response)
    {
        Token = response.Token;
        FullName = response.FullName;
        Email = response.Email;
        UserId = response.UserId;
    }

    public void LogOut()
    {
        Token = null;
        FullName = null;
        Email = null;
        UserId = 0;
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
    // ---------- Auth (UC1, UC2) ----------

    public async Task RegisterAsync(string fullName, string email, string password)
    {
        var response = await SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/register", new { fullName, email, password });
        auth.LogIn(response);
    }

    public async Task LoginAsync(string email, string password)
    {
        var response = await SendAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", new { email, password });
        auth.LogIn(response);
    }

    // ---------- Groups (UC3, UC4, UC5) ----------

    public Task<List<GroupSummary>> GetGroupsAsync() =>
        SendAsync<List<GroupSummary>>(HttpMethod.Get, "api/groups");

    public Task<GroupDetail> GetGroupAsync(int groupId) =>
        SendAsync<GroupDetail>(HttpMethod.Get, $"api/groups/{groupId}");

    public Task<GroupDetail> CreateGroupAsync(string name, decimal contributionAmount, string frequency, DateOnly startDate) =>
        SendAsync<GroupDetail>(HttpMethod.Post, "api/groups",
            new { name, contributionAmount, currency = "EUR", frequency, startDate });

    public Task DeleteGroupAsync(int groupId) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/groups/{groupId}");

    // ---------- Members (UC6, UC9) ----------

    public Task AddMemberAsync(int groupId, string email) =>
        SendNoContentAsync(HttpMethod.Post, $"api/groups/{groupId}/members", new { email });

    public Task RemoveMemberAsync(int groupId, int membershipId) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/groups/{groupId}/members/{membershipId}");

    public Task StartGroupAsync(int groupId) =>
        SendNoContentAsync(HttpMethod.Post, $"api/groups/{groupId}/start");

    // ---------- Rounds and payments (UC10, UC11, UC13, UC14) ----------

    // Returns null when there is no current round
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

    public Task RecordPaymentAsync(int roundId, int membershipId, decimal amount) =>
        SendNoContentAsync(HttpMethod.Post, $"api/rounds/{roundId}/contributions", new { membershipId, amount });

    public Task<PayoutResult> PayOutAsync(int roundId) =>
        SendAsync<PayoutResult>(HttpMethod.Post, $"api/rounds/{roundId}/payout");

    public Task<GroupReport> GetSummaryAsync(int groupId) =>
        SendAsync<GroupReport>(HttpMethod.Get, $"api/groups/{groupId}/summary");

    // ---------- Invitations (UC15 - UC20) ----------

    public Task<List<Invitation>> GetInvitationsAsync(int groupId) =>
        SendAsync<List<Invitation>>(HttpMethod.Get, $"api/groups/{groupId}/invitations");

    // No email = shared link (up to 10 people); email = personal invite for one person
    public Task<Invitation> CreateInvitationAsync(int groupId, string? email) =>
        SendAsync<Invitation>(HttpMethod.Post, $"api/groups/{groupId}/invitations",
            new { email, expiresInDays = 7, maxUses = email == null ? 10 : (int?)null });

    public Task RevokeInvitationAsync(int invitationId) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/invitations/{invitationId}");

    public Task<InvitationPreview> PreviewInvitationAsync(string token) =>
        SendAsync<InvitationPreview>(HttpMethod.Get, $"api/invitations/{Uri.EscapeDataString(token)}");

    public Task<JoinResult> AcceptInvitationAsync(string token) =>
        SendAsync<JoinResult>(HttpMethod.Post, $"api/invitations/{Uri.EscapeDataString(token)}/accept");

    public Task<List<MyInvitation>> GetMyInvitationsAsync() =>
        SendAsync<List<MyInvitation>>(HttpMethod.Get, "api/me/invitations");

    // ---------- Sending requests ----------

    private async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        using var response = await SendRawAsync(method, url, body);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task SendNoContentAsync(HttpMethod method, string url, object? body = null)
    {
        using var _ = await SendRawAsync(method, url, body);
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

    // The API sends errors as ProblemDetails - show its message (or the validation errors)
    private static async Task<string> ReadProblemAsync(HttpResponseMessage response)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<Problem>();
            if (problem?.Errors is { Count: > 0 })
                return string.Join(" ", problem.Errors.Values.SelectMany(messages => messages));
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
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}