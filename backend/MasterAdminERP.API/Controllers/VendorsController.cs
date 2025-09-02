using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MasterAdminERP.API.Data;
using MasterAdminERP.API.Models;

namespace MasterAdminERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VendorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VendorsController> _logger;

        public VendorsController(ApplicationDbContext context, ILogger<VendorsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vendor>>> GetVendors(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            try
            {
                var query = _context.Vendors.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(v => v.VendorName.Contains(search) ||
                                           v.ContactPerson.Contains(search) ||
                                           v.Email.Contains(search));
                }

                var totalCount = await query.CountAsync();
                var vendors = await query
                    .OrderBy(v => v.VendorName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                return Ok(vendors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting vendors");
                return StatusCode(500, new { message = "An error occurred while fetching vendors" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Vendor>> GetVendor(int id)
        {
            try
            {
                var vendor = await _context.Vendors.FindAsync(id);
                if (vendor == null)
                {
                    return NotFound();
                }

                return Ok(vendor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting vendor {VendorId}", id);
                return StatusCode(500, new { message = "An error occurred while fetching the vendor" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Inventory Manager")]
        public async Task<ActionResult<Vendor>> CreateVendor([FromBody] Vendor vendor)
        {
            try
            {
                vendor.CreatedAt = DateTime.UtcNow;
                vendor.UpdatedAt = DateTime.UtcNow;

                _context.Vendors.Add(vendor);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetVendor), new { id = vendor.VendorId }, vendor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vendor");
                return StatusCode(500, new { message = "An error occurred while creating the vendor" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Inventory Manager")]
        public async Task<ActionResult<Vendor>> UpdateVendor(int id, [FromBody] Vendor vendor)
        {
            try
            {
                var existingVendor = await _context.Vendors.FindAsync(id);
                if (existingVendor == null)
                {
                    return NotFound();
                }

                existingVendor.VendorName = vendor.VendorName;
                existingVendor.ContactPerson = vendor.ContactPerson;
                existingVendor.Email = vendor.Email;
                existingVendor.Phone = vendor.Phone;
                existingVendor.Address = vendor.Address;
                existingVendor.City = vendor.City;
                existingVendor.State = vendor.State;
                existingVendor.Country = vendor.Country;
                existingVendor.PostalCode = vendor.PostalCode;
                existingVendor.TaxId = vendor.TaxId;
                existingVendor.PaymentTerms = vendor.PaymentTerms;
                existingVendor.IsActive = vendor.IsActive;
                existingVendor.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(existingVendor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating vendor {VendorId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the vendor" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteVendor(int id)
        {
            try
            {
                var vendor = await _context.Vendors.FindAsync(id);
                if (vendor == null)
                {
                    return NotFound();
                }

                // Check if vendor has any purchase orders
                var hasPurchaseOrders = await _context.PurchaseOrders.AnyAsync(po => po.VendorId == id);
                if (hasPurchaseOrders)
                {
                    return BadRequest(new { message = "Cannot delete vendor with existing purchase orders" });
                }

                _context.Vendors.Remove(vendor);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vendor {VendorId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the vendor" });
            }
        }
    }
}
