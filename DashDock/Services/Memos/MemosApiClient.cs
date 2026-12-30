using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DashDock.Models.Memos;

namespace DashDock.Services.Memos
{
    public class MemosApiClient : IMemosApiClient
    {
        private readonly HttpClient httpClient;
        private readonly JsonSerializerOptions jsonOptions;

        /// <summary>
        /// <see cref="MemosApiClient"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="httpClient">HTTP 通信に使用する <see cref="HttpClient"/> インスタンス。</param>
        public MemosApiClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
            jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString,
            };
        }

        /// <summary>
        /// メモを新規作成（投稿）します。
        /// </summary>
        /// <param name="content">作成するメモの本文内容。</param>
        /// <param name="visibility">メモの公開範囲（デフォルトは "PRIVATE"）。</param>
        /// <param name="cancellationToken">処理をキャンセルするためのキャンセレーション トークン。</param>
        /// <returns>作成されたメモのレスポンス JSON 文字列を表すタスク。</returns>
        public async Task<string> CreateMemoAsync(
            string content,
            string visibility = "PRIVATE",
            CancellationToken cancellationToken = default)
        {
            var requestBody = new CreateMemoRequest
            {
                Content = content,
                Visibility = visibility,
            };

            var json = JsonSerializer.Serialize(requestBody, jsonOptions);
            using var requestContent = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await httpClient.PostAsync("api/v1/memos", requestContent, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorDetail = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new HttpRequestException($"メモの作成に失敗しました: {response.StatusCode}\n{errorDetail}");
            }

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }

        /// <summary>
        /// 画像アタッチメント一覧を取得します。
        /// </summary>
        /// <param name="pageSize">1 ページあたりに取得する最大件数（デフォルトは 50）。</param>
        /// <param name="pageToken">次ページを取得するためのページトークン。null の場合は最初のページを取得します。</param>
        /// <param name="cancellationToken">処理をキャンセルするためのキャンセレーション トークン。</param>
        /// <returns>画像アタッチメント一覧を含む <see cref="ListAttachmentsResponse"/> を表すタスク。</returns>
        public async Task<ListAttachmentsResponse> GetImageAttachmentsAsync(
            int pageSize = 50,
            string? pageToken = null,
            CancellationToken cancellationToken = default)
        {
            // memos API の CEL フィルタを使用して画像形式のみに絞り込み
            var filterQuery = Uri.EscapeDataString("mime_type.startsWith('image/')");
            var requestUrl = $"api/v1/attachments?pageSize={pageSize}&filter={filterQuery}";

            if (!string.IsNullOrEmpty(pageToken))
            {
                requestUrl += $"&pageToken={Uri.EscapeDataString(pageToken)}";
            }

            using var response = await httpClient.GetAsync(requestUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var result = await JsonSerializer.DeserializeAsync<ListAttachmentsResponse>(
                contentStream,
                jsonOptions,
                cancellationToken);

            if (result == null)
            {
                return new ListAttachmentsResponse();
            }

            return result;
        }

        /// <summary>
        /// アタッチメントの画像バイナリをバイト配列としてダウンロードします。
        /// </summary>
        /// <param name="attachment">ダウンロード対象のアタッチメント情報。</param>
        /// <param name="cancellationToken">処理をキャンセルするためのキャンセレーション トークン。</param>
        /// <returns>ダウンロードされた画像バイナリのバイト配列を表すタスク。</returns>
        public async Task<byte[]> DownloadAttachmentBytesAsync(
            AttachmentDto attachment,
            CancellationToken cancellationToken = default)
        {
            if (attachment == null)
            {
                throw new ArgumentNullException(nameof(attachment));
            }

            var downloadUrl = BuildDownloadUrl(attachment);
            using var response = await httpClient.GetAsync(downloadUrl, cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        /// <summary>
        /// アタッチメントのダウンロードURLを構築します。
        /// </summary>
        /// <param name="attachment">URL を構築する対象のアタッチメント情報。</param>
        /// <returns>構築されたダウンロード URL 文字列。</returns>
        private string BuildDownloadUrl(AttachmentDto attachment)
        {
            // S3 などの外部ストレージ直リンクが存在する場合は優先
            if (!string.IsNullOrEmpty(attachment.ExternalLink))
            {
                return attachment.ExternalLink;
            }

            // memos の標準ファイル配信パス: /file/{attachment.name}/{attachment.filename}
            // attachment.name は "attachments/123" 形式
            if (!string.IsNullOrEmpty(attachment.Filename))
            {
                return $"file/{attachment.Name}/{Uri.EscapeDataString(attachment.Filename)}";
            }

            // ファイル名がない場合のフォールバック（/file/{attachment.name}）
            return $"file/{attachment.Name}";
        }
    }
}