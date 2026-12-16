using System.Text.Json.Serialization;

namespace DashDock.Models.Memos
{
    /// <summary>
    /// メモ作成リクエスト
    /// </summary>
    public record CreateMemoRequest
    {
        [JsonPropertyName("content")]
        public string Content { get; init; } = string.Empty;

        [JsonPropertyName("visibility")]
        public string Visibility { get; init; } = "PRIVATE";
    }
}
