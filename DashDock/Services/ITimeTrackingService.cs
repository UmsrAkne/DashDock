using DashDock.Models;

namespace DashDock.Services
{
    public interface ITimeTrackingService
    {
        /// <summary>
        /// 新しいタスク名が追加された際に発火するイベント。
        /// </summary>
        event EventHandler<string>? FrequentTaskNameAdded;

        Task PostTimeEntryAsync(TimeEntry timeEntry);

        Task<TimeEntry?> GetCurrentTimeEntryAsync();

        List<string> GetFrequentTaskNames();

        /// <summary>
        /// タスク名をリストに追加し、設定ファイルへ保存します。
        /// </summary>
        /// <param name="taskName">
        /// する追加するタスク名
        /// </param>
        void AddFrequentTaskName(string taskName);
    }
}