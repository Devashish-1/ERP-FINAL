using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MasterAdminERP.API.Data;
using MasterAdminERP.API.DTOs;
using MasterAdminERP.API.Models;

namespace MasterAdminERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PurchaseOrdersController> _logger;

        public PurchaseOrdersController(ApplicationDbContext context, ILogger<PurchaseOrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseOrderDto>>> GetPurchaseOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? status = null,
            [FromQuery] int? vendorId = null)
        {
            try
            {
                var query = _context.PurchaseOrders
                    .Include(po => po.Vendor)
                    .Include(po => po.CreatedByUser)
                    .Include(po => po.ApprovedByUser)
                    .Include(po => po.PurchaseOrderItems)
                        .ThenInclude(poi => poi.Product)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(po => po.PONumber.Contains(search) ||
                                           po.Vendor.VendorName.Contains(search));
                }

                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(po => po.Status == status);
                }

                if (vendorId.HasValue)
                {
                    query = query.Where(po => po.VendorId == vendorId.Value);
                }

                var totalCount = await query.CountAsync();
                var purchaseOrders = await query
                    .OrderByDescending(po => po.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(po => new PurchaseOrderDto
                    {
                        PurchaseOrderId = po.PurchaseOrderId,
                        PONumber = po.PONumber,
                        VendorId = po.VendorId,
                        VendorName = po.Vendor.VendorName,
                        OrderDate = po.OrderDate,
                        ExpectedDeliveryDate = po.ExpectedDeliveryDate,
                        Status = po.Status,
                        TotalAmount = po.TotalAmount,
                        CreatedBy = po.CreatedBy,
                        CreatedByName = po.CreatedByUser.FirstName + " " + po.CreatedByUser.LastName,
                        ApprovedBy = po.ApprovedBy,
                        ApprovedByName = po.ApprovedByUser != null ? 
                            po.ApprovedByUser.FirstName + " " + po.ApprovedByUser.LastName : null,
                        ApprovedAt = po.ApprovedAt,
                        Notes = po.Notes,
                        CreatedAt = po.CreatedAt,
                        Items = po.PurchaseOrderItems.Select(poi => new PurchaseOrderItemDto
                        {
                            POItemId = poi.POItemId,
                            ProductId = poi.ProductId,
                            ProductName = poi.Product.ProductName,
                            ProductCode = poi.Product.ProductCode,
                            Quantity = poi.Quantity,
                            UnitPrice = poi.UnitPrice,
                            TotalPrice = poi.TotalPrice,
                            DeliveredQuantity = poi.DeliveredQuantity
                        }).ToList()
                    })
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                return Ok(purchaseOrders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting purchase orders");
                return StatusCode(500, new { message = "An error occurred while fetching purchase orders" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseOrderDto>> GetPurchaseOrder(int id)
        {
            try
            {
                var purchaseOrder = await _context.PurchaseOrders
                    .Include(po => po.Vendor)
                    .Include(po => po.CreatedByUser)
                    .Include(po => po.ApprovedByUser)
                    .Include(po => po.PurchaseOrderItems)
                        .ThenInclude(poi => poi.Product)
                    .FirstOrDefaultAsync(po => po.PurchaseOrderId == id);

                if (purchaseOrder == null)
                {
                    return NotFound();
                }

                var purchaseOrderDto = new PurchaseOrderDto
                {
                    PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                    PONumber = purchaseOrder.PONumber,
                    VendorId = purchaseOrder.VendorId,
                    VendorName = purchaseOrder.Vendor.VendorName,
                    OrderDate = purchaseOrder.OrderDate,
                    ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate,
                    Status = purchaseOrder.Status,
                    TotalAmount = purchaseOrder.TotalAmount,
                    CreatedBy = purchaseOrder.CreatedBy,
                    CreatedByName = purchaseOrder.CreatedByUser.FirstName + " " + purchaseOrder.CreatedByUser.LastName,
                    ApprovedBy = purchaseOrder.ApprovedBy,
                    ApprovedByName = purchaseOrder.ApprovedByUser != null ? 
                        purchaseOrder.ApprovedByUser.FirstName + " " + purchaseOrder.ApprovedByUser.LastName : null,
                    ApprovedAt = purchaseOrder.ApprovedAt,
                    Notes = purchaseOrder.Notes,
                    CreatedAt = purchaseOrder.CreatedAt,
                    Items = purchaseOrder.PurchaseOrderItems.Select(poi => new PurchaseOrderItemDto
                    {
                        POItemId = poi.POItemId,
                        ProductId = poi.ProductId,
                        ProductName = poi.Product.ProductName,
                        ProductCode = poi.Product.ProductCode,
                        Quantity = poi.Quantity,
                        UnitPrice = poi.UnitPrice,
                        TotalPrice = poi.TotalPrice,
                        DeliveredQuantity = poi.DeliveredQuantity
                    }).ToList()
                };

                return Ok(purchaseOrderDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting purchase order {PurchaseOrderId}", id);
                return StatusCode(500, new { message = "An error occurred while fetching the purchase order" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Inventory Manager")]
        public async Task<ActionResult<PurchaseOrderDto>> CreatePurchaseOrder([FromBody] CreatePurchaseOrderDto createPurchaseOrderDto)
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized();
                }

                // Generate PO Number
                var poNumber = await GeneratePONumber();

                var purchaseOrder = new PurchaseOrder
                {
                    PONumber = poNumber,
                    VendorId = createPurchaseOrderDto.VendorId,
                    OrderDate = createPurchaseOrderDto.OrderDate,
                    ExpectedDeliveryDate = createPurchaseOrderDto.ExpectedDeliveryDate,
                    Status = "Pending",
                    TotalAmount = 0,
                    CreatedBy = userId,
                    Notes = createPurchaseOrderDto.Notes,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.PurchaseOrders.Add(purchaseOrder);
                await _context.SaveChangesAsync();

                // Add items
                decimal totalAmount = 0;
                foreach (var item in createPurchaseOrderDto.Items)
                {
                    var totalPrice = item.Quantity * item.UnitPrice;
                    totalAmount += totalPrice;

                    var purchaseOrderItem = new PurchaseOrderItem
                    {
                        PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = totalPrice,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.PurchaseOrderItems.Add(purchaseOrderItem);
                }

                // Update total amount
                purchaseOrder.TotalAmount = totalAmount;
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPurchaseOrder), new { id = purchaseOrder.PurchaseOrderId }, 
                    await GetPurchaseOrderDto(purchaseOrder.PurchaseOrderId));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating purchase order");
                return StatusCode(500, new { message = "An error occurred while creating the purchase order" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Inventory Manager")]
        public async Task<ActionResult<PurchaseOrderDto>> UpdatePurchaseOrder(int id, [FromBody] UpdatePurchaseOrderDto updatePurchaseOrderDto)
        {
            try
            {
                var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
                if (purchaseOrder == null)
                {
                    return NotFound();
                }

                if (purchaseOrder.Status == "Delivered" || purchaseOrder.Status == "Cancelled")
                {
                    return BadRequest(new { message = "Cannot update delivered or cancelled purchase orders" });
                }

                purchaseOrder.ExpectedDeliveryDate = updatePurchaseOrderDto.ExpectedDeliveryDate;
                purchaseOrder.Status = updatePurchaseOrderDto.Status;
                purchaseOrder.Notes = updatePurchaseOrderDto.Notes;
                purchaseOrder.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(await GetPurchaseOrderDto(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating purchase order {PurchaseOrderId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the purchase order" });
            }
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin,Finance")]
        public async Task<ActionResult> ApprovePurchaseOrder(int id)
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized();
                }

                var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
                if (purchaseOrder == null)
                {
                    return NotFound();
                }

                if (purchaseOrder.Status != "Pending")
                {
                    return BadRequest(new { message = "Only pending purchase orders can be approved" });
                }

                purchaseOrder.Status = "Approved";
                purchaseOrder.ApprovedBy = userId;
                purchaseOrder.ApprovedAt = DateTime.UtcNow;
                purchaseOrder.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Purchase order approved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving purchase order {PurchaseOrderId}", id);
                return StatusCode(500, new { message = "An error occurred while approving the purchase order" });
            }
        }

        private async Task<string> GeneratePONumber()
        {
            var today = DateTime.Today;
            var year = today.Year;
            var month = today.Month.ToString("D2");
            
            var lastPO = await _context.PurchaseOrders
                .Where(po => po.PONumber.StartsWith($"PO-{year}{month}"))
                .OrderByDescending(po => po.PONumber)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastPO != null)
            {
                var lastNumber = lastPO.PONumber.Substring(8); // Remove "PO-YYYYMM" prefix
                if (int.TryParse(lastNumber, out int parsedNumber))
                {
                    nextNumber = parsedNumber + 1;
                }
            }

            return $"PO-{year}{month}{nextNumber:D3}";
        }

        private async Task<PurchaseOrderDto> GetPurchaseOrderDto(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders
                .Include(po => po.Vendor)
                .Include(po => po.CreatedByUser)
                .Include(po => po.ApprovedByUser)
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(poi => poi.Product)
                .FirstOrDefaultAsync(po => po.PurchaseOrderId == id);

            return new PurchaseOrderDto
            {
                PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                PONumber = purchaseOrder.PONumber,
                VendorId = purchaseOrder.VendorId,
                VendorName = purchaseOrder.Vendor.VendorName,
                OrderDate = purchaseOrder.OrderDate,
                ExpectedDeliveryDate = purchaseOrder.ExpectedDeliveryDate,
                Status = purchaseOrder.Status,
                TotalAmount = purchaseOrder.TotalAmount,
                CreatedBy = purchaseOrder.CreatedBy,
                CreatedByName = purchaseOrder.CreatedByUser.FirstName + " " + purchaseOrder.CreatedByUser.LastName,
                ApprovedBy = purchaseOrder.ApprovedBy,
                ApprovedByName = purchaseOrder.ApprovedByUser != null ? 
                    purchaseOrder.ApprovedByUser.FirstName + " " + purchaseOrder.ApprovedByUser.LastName : null,
                ApprovedAt = purchaseOrder.ApprovedAt,
                Notes = purchaseOrder.Notes,
                CreatedAt = purchaseOrder.CreatedAt,
                Items = purchaseOrder.PurchaseOrderItems.Select(poi => new PurchaseOrderItemDto
                {
                    POItemId = poi.POItemId,
                    ProductId = poi.ProductId,
                    ProductName = poi.Product.ProductName,
                    ProductCode = poi.Product.ProductCode,
                    Quantity = poi.Quantity,
                    UnitPrice = poi.UnitPrice,
                    TotalPrice = poi.TotalPrice,
                    DeliveredQuantity = poi.DeliveredQuantity
                }).ToList()
            };
        }
    }
}
