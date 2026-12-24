namespace DashDock.Models
{
    public class ContributionDay
    {
        public DateTime Date { get; set; }

        /// <summary>
        /// 草の濃さレベル (0: なし, 1: 薄い, 2: 中, 3: 濃い, 4: 最も濃い)
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// コントリビューション数（取得できた場合）
        /// </summary>
        public int Count { get; set; }
    }
}
