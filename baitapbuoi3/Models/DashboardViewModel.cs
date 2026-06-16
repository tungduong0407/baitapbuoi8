namespace StudentManagement.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<string> ChartLabels { get; set; } = new();
        public List<decimal> ChartRevenues { get; set; } = new();
        public List<string> PieLabels { get; set; } = new();
        public List<int> PieCounts { get; set; } = new();
    }
}
