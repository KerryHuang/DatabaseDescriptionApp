namespace Specurai.Application.Services;

/// <summary>
/// 測試連線結果；失敗時帶錯誤訊息供使用者判斷原因（TLS 握手、防火牆、驗證等）
/// </summary>
public sealed record ConnectionTestResult(bool Success, string? ErrorMessage)
{
    public static ConnectionTestResult Succeeded() => new(true, null);

    public static ConnectionTestResult Failed(string errorMessage) => new(false, errorMessage);
}
