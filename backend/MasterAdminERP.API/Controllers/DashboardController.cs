using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MasterAdminERP.API.Data;
using MasterAdminERP.API.DTOs;

namespace MasterAdminERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ApplicationDbContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            try
            {
                var today = DateTime.Today;
                var startOfMonth = new DateTime(today.Year, today.Month, 1);

                // Get KPIs
                var totalStock = await _context.Inventory.SumAsync(i => i.QuantityAvailable);
                var pendingPurchaseOrders = await _context.PurchaseOrders.CountAsync(po => po.Status == "Pending");
                
                var salesToday = await _context.SalesOrders
                    .Where(so => so.OrderDate.Date == today)
                    .SumAsync(so => so.FinalAmount);
                
                var salesThisMonth = await _context.SalesOrders
                    .Where(so => so.OrderDate >= startOfMonth)
                    .SumAsync(so => so.FinalAmount);
                
                var outstandingPayments = await _context.Invoices
                    .Where(i => i.Status == "Pending" || i.Status == "Overdue")
                    .SumAsync(i => i.TotalAmount);
                
                // Calculate vendor performance rating (simplified)
                var vendorPerformanceRating = await CalculateVendorPerformanceRating();

                var kpis = new DashboardKpiDto
                {
                    TotalStock = totalStock,
                    PendingPurchaseOrders = pendingPurchaseOrders,
                    SalesToday = salesToday,
                    SalesThisMonth = salesThisMonth,
                    OutstandingPayments = outstandingPayments,
                    VendorPerformanceRating = vendorPerformanceRating
                };

                // Get sales trends for the last 6 months
                var salesTrends = await GetSalesTrends();

                // Get low stock alerts
                var lowStockAlerts = await GetLowStockAlerts();

                // Get recent notifications
                var notifications = await GetRecentNotifications();

                var dashboard = new DashboardDto
                {
                    KPIs = kpis,
                    SalesTrends = salesTrends,
                    LowStockAlerts = lowStockAlerts,
                    Notifications = notifications
                };

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard data");
                return StatusCode(500, new { message = "An error occurred while fetching dashboard data" });
            }
        }

        private async Task<decimal> CalculateVendorPerformanceRating()
        {
            // Simplified calculation - in real scenario, this would be more complex
            var totalVendors = await _context.Vendors.CountAsync(v => v.IsActive);
            if (totalVendors == 0) return 0;

            var onTimeDeliveries = await _context.PurchaseOrders
                .CountAsync(po => po.Status == "Delivered" && po.ExpectedDeliveryDate >= po.UpdatedAt);

            return totalVendors > 0 ? (decimal)onTimeDeliveries / totalVendors * 100 : 0;
        }

        private async Task<List<SalesTrendDto>> GetSalesTrends()
        {
            var trends = new List<SalesTrendDto>();
            var endDate = DateTime.Today;
            var startDate = endDate.AddMonths(-6);

            for (int i = 0; i < 6; i++)
            {
                var monthStart = startDate.AddMonths(i);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                var sales = await _context.SalesOrders
                    .Where(so => so.OrderDate >= monthStart && so.OrderDate <= monthEnd)
                    .SumAsync(so => so.FinalAmount);

                var purchases = await _context.PurchaseOrders
                    .Where(po => po.OrderDate >= monthStart && po.OrderDate <= monthEnd)
                    .SumAsync(po => po.TotalAmount);

                trends.Add(new SalesTrendDto
                {
                    Month = monthStart.ToString("MMM yyyy"),
                    Sales = sales,
                    Purchases = purchases
                });
            }

            return trends;
        }

        private async Task<List<LowStockAlertDto>> GetLowStockAlerts()
        {
            var alerts = await _context.Inventory
                .Include(i => i.Product)
                .Where(i => i.QuantityAvailable <= i.Product.MinStockLevel)
                .Select(i => new LowStockAlertDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.ProductName,
                    ProductCode = i.Product.ProductCode,
                    CurrentStock = i.QuantityAvailable,
                    MinStockLevel = i.Product.MinStockLevel
                })
                .Take(10)
                .ToListAsync();

            return alerts;
        }

        private async Task<List<NotificationDto>> GetRecentNotifications()
        {
            var notifications = await _context.Notifications
                .Where(n => !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();

            return notifications;
        }
    }
}
