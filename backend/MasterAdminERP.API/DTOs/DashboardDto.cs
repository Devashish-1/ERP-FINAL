namespace MasterAdminERP.API.DTOs
{
    public class DashboardKpiDto
    {
        public int TotalStock { get; set; }
        public int PendingPurchaseOrders { get; set; }
        public decimal SalesToday { get; set; }
        public decimal SalesThisMonth { get; set; }
        public decimal OutstandingPayments { get; set; }
        public decimal VendorPerformanceRating { get; set; }
    }

    public class SalesTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Sales { get; set; }
        public decimal Purchases { get; set; }
    }

    public class LowStockAlertDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int MinStockLevel { get; set; }
    }

    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DashboardDto
    {
        public DashboardKpiDto KPIs { get; set; } = new();
        public List<SalesTrendDto> SalesTrends { get; set; } = new();
        public List<LowStockAlertDto> LowStockAlerts { get; set; } = new();
        public List<NotificationDto> Notifications { get; set; } = new();
    }
}
