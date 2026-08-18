namespace OCMS2.ViewModels
{
    public class DashboardViewModel
    {
        // KPI Cards
        public int TotalCustomers { get; set; }
        public int TotalShipments { get; set; }
        public int PendingShipments { get; set; }
        public int DeliveredShipments { get; set; }
        public int CancelledShipments { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingDeliveries { get; set; }

        // Chart Data — Shipment Status (Pie/Doughnut)
        public Dictionary<string, int> ShipmentStatusBreakdown { get; set; } = new();

        // Chart Data — Monthly Shipments (Bar, 6 bilood ugu dambeeyay)
        public Dictionary<string, int> MonthlyShipments { get; set; } = new();

        // Chart Data — Revenue Trend (Line, 6 bilood ugu dambeeyay)
        public Dictionary<string, decimal> MonthlyRevenue { get; set; } = new();

        // Widgets
        public List<Shipment> LatestShipments { get; set; } = new();
        public List<Payment> LatestPayments { get; set; } = new();
    }
}