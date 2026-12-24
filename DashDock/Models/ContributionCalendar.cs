namespace DashDock.Models
{
    public class ContributionCalendar
    {
        public int TotalContributions { get; set; }

        public List<ContributionWeek> Weeks { get; set; } = new ();
    }
}
