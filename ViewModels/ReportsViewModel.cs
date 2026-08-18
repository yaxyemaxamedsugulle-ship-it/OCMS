namespace OCMS2.ViewModels
{
    public class RevenueReportRow
    {
        public string Month { get; set; } = string.Empty;
        public int TotalShipments { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PaidCount { get; set; }
        public int PendingCount { get; set; }
    }
}