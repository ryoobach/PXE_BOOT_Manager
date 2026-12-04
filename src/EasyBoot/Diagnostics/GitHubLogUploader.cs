using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace EasyBoot.Diagnostics;

public static class GitHubLogUploader
{
    private const string TokenKey = "easyboot_github_token";
    private const string Repository = "ryoobach/PXE_BOOT_Manager";
    private static readonly HttpClient Client = new();

    public static Task<string?> GetSavedTokenAsync() => SecureStorage.Default.GetAsync(TokenKey);

    public static Task SaveTokenAsync(string token) => SecureStorage.Default.SetAsync(TokenKey, token.Trim());

    public static void ClearToken() => SecureStorage.Default.Remove(TokenKey);

    public static async Task<string> UploadCurrentLogAsync()
    {
        var token = await GetSavedTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("GitHub 인증 토큰이 등록되지 않았습니다.");

        var now = DateTimeOffset.Now;
        var fileName = $"easyboot-{now:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.log";
        var path = $"Logs/Incoming/{fileName}";
        var content = AppLogger.ReadCurrentLog();
        var body = new
        {
            message = $"Add EasyBoot diagnostic log {now:yyyy-MM-dd HH:mm:ss}",
            content = Convert.ToBase64String(Encoding.UTF8.GetBytes(content))
        };

        using var request = new HttpRequestMessage(HttpMethod.Put,
            $"https://api.github.com/repos/{Repository}/contents/{path}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.UserAgent.ParseAdd("EasyBoot-Diagnostics/0.01");
        request.Headers.Accept.ParseAdd("application/vnd.github+json");
        request.Content = JsonContent.Create(body);

        using var response = await Client.SendAsync(request);
        var responseText = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            var detail = response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                         response.StatusCode == System.Net.HttpStatusCode.Forbidden
                ? "GitHub 인증 실패 또는 저장소 Contents 쓰기 권한이 없습니다."
                : $"GitHub 전송 실패: {(int)response.StatusCode} {response.ReasonPhrase}";
            AppLogger.Error(detail);
            throw new InvalidOperationException(detail);
        }

        AppLogger.MarkSent(fileName);
        AppLogger.Info($"Diagnostic log uploaded to repository path: {path}");
        return path;
    }
}