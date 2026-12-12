using System.IO;
using System.Text.Json;
using DashDock.Models.Memos;

namespace DashDock.Services.Memos
{
    public class LocalImageCacheService
    {
        private readonly string cacheDirectoryName = "cacheImages";

        public LocalImageCacheService()
        {
            Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, cacheDirectoryName));
        }

        private string CacheDirectoryPath => Path.Combine(AppContext.BaseDirectory, cacheDirectoryName);

        /// <summary>
        /// 入力された AttachmentDto からファイル名を生成してローカルにファイルとして byte 配列を保存します。
        /// 同時に attachment の情報をサイドカーファイルとして保存します。
        /// </summary>
        /// <param name="attachment">生成するファイルの情報</param>
        /// <param name="bytes">生成するファイルのバイト配列</param>
        /// <returns>非同期を表す Task</returns>
        public virtual async Task SaveLocalImageAsync(AttachmentDto attachment, byte[] bytes)
        {
            // "name": "attachments/gBNRmgZAfJsL7mu75PJrmC",
            var fileName = attachment.GetAttachmentId() + ".png";
            var path = BuildFilePath(fileName);

            await File.WriteAllBytesAsync(path, bytes);

            var jsonPath = Path.ChangeExtension(path, ".json");
            var json = JsonSerializer.Serialize(attachment);
            await File.WriteAllTextAsync(jsonPath, json);
        }

        /// <summary>
        /// attachment の情報をもとに、ローカルにファイルが存在するか判定します。
        /// </summary>
        /// <param name="attachment">チェックする画像のメタデータ。</param>
        /// <returns>該当する画像がローカルに存在するかどうか。</returns>
        public virtual bool ExistsLocalImage(AttachmentDto attachment)
        {
            var filePath = BuildFilePath(attachment.GetAttachmentId() + ".png");
            return File.Exists(filePath);
        }

        public virtual string GetLocalImagePath(AttachmentDto attachment)
        {
            var path = BuildFilePath(attachment.GetAttachmentId() + ".png");
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("キャッシュ画像が見つかりません。", path);
            }

            return path;
        }

        public virtual IReadOnlyList<string> GetCachedImagePaths()
        {
            if (!Directory.Exists(CacheDirectoryPath))
            {
                return Array.Empty<string>();
            }

            return Directory.GetFiles(CacheDirectoryPath, "*.png");
        }

        private string BuildFilePath(string fileName)
        {
            var baseDirectory = AppContext.BaseDirectory;
            return Path.Combine(baseDirectory, cacheDirectoryName, fileName);
        }
    }
}