using DashDock.Models;

namespace DashDock.Services
{
    public interface IGitHubContributionService
    {
        /// <summary>
        /// 指定したユーザーの公開コントリビューション情報（パブリックの草）を取得します。
        /// </summary>
        /// <param name="userName">GitHubユーザー名</param>
        /// <param name="cancellationToken">キャンセレーショントークン</param>
        /// <returns>コントリビューションカレンダー情報。失敗時は null。</returns>
        Task<ContributionCalendar?> GetPublicContributionsAsync(string userName, CancellationToken cancellationToken = default);
    }
}
