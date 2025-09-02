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
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] int? categoryId = null)
        {
            try
            {
                var query = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Inventory)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p => p.ProductName.Contains(search) || 
                                           p.ProductCode.Contains(search) ||
                                           p.Description.Contains(search));
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(p => p.CategoryId == categoryId.Value);
                }

                var totalCount = await query.CountAsync();
                var products = await query
                    .OrderBy(p => p.ProductName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        ProductCode = p.ProductCode,
                        ProductName = p.ProductName,
                        Description = p.Description,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category != null ? p.Category.CategoryName : null,
                        UnitOfMeasure = p.UnitOfMeasure,
                        PurchasePrice = p.PurchasePrice,
                        SellingPrice = p.SellingPrice,
                        MinStockLevel = p.MinStockLevel,
                        MaxStockLevel = p.MaxStockLevel,
                        CurrentStock = p.Inventory.Sum(i => i.QuantityAvailable),
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt
                    })
                    .ToListAsync();

                Response.Headers.Add("X-Total-Count", totalCount.ToString());
                Response.Headers.Add("X-Page", page.ToString());
                Response.Headers.Add("X-Page-Size", pageSize.ToString());

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products");
                return StatusCode(500, new { message = "An error occurred while fetching products" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Inventory)
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                if (product == null)
                {
                    return NotFound();
                }

                var productDto = new ProductDto
                {
                    ProductId = product.ProductId,
                    ProductCode = product.ProductCode,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    CategoryId = product.CategoryId,
                    CategoryName = product.Category?.CategoryName,
                    UnitOfMeasure = product.UnitOfMeasure,
                    PurchasePrice = product.PurchasePrice,
                    SellingPrice = product.SellingPrice,
                    MinStockLevel = product.MinStockLevel,
                    MaxStockLevel = product.MaxStockLevel,
                    CurrentStock = product.Inventory.Sum(i => i.QuantityAvailable),
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt
                };

                return Ok(productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product {ProductId}", id);
                return StatusCode(500, new { message = "An error occurred while fetching the product" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Inventory Manager")]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto createProductDto)
        {
            try
            {
                // Check if product code already exists
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductCode == createProductDto.ProductCode);

                if (existingProduct != null)
                {
                    return BadRequest(new { message = "Product code already exists" });
                }

                var product = new Product
                {
                    ProductCode = createProductDto.ProductCode,
                    ProductName = createProductDto.ProductName,
                    Description = createProductDto.Description,
                    CategoryId = createProductDto.CategoryId,
                    UnitOfMeasure = createProductDto.UnitOfMeasure,
                    PurchasePrice = createProductDto.PurchasePrice,
                    SellingPrice = createProductDto.SellingPrice,
                    MinStockLevel = createProductDto.MinStockLevel,
                    MaxStockLevel = createProductDto.MaxStockLevel,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                // Create initial inventory record
                var inventory = new Inventory
                {
                    ProductId = product.ProductId,
                    QuantityAvailable = 0,
                    QuantityReserved = 0,
                    QuantityPending = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Inventory.Add(inventory);
                await _context.SaveChangesAsync();

                var productDto = new ProductDto
                {
                    ProductId = product.ProductId,
                    ProductCode = product.ProductCode,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    CategoryId = product.CategoryId,
                    UnitOfMeasure = product.UnitOfMeasure,
                    PurchasePrice = product.PurchasePrice,
                    SellingPrice = product.SellingPrice,
                    MinStockLevel = product.MinStockLevel,
                    MaxStockLevel = product.MaxStockLevel,
                    CurrentStock = 0,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt
                };

                return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500, new { message = "An error occurred while creating the product" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Inventory Manager")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                product.ProductName = updateProductDto.ProductName;
                product.Description = updateProductDto.Description;
                product.CategoryId = updateProductDto.CategoryId;
                product.UnitOfMeasure = updateProductDto.UnitOfMeasure;
                product.PurchasePrice = updateProductDto.PurchasePrice;
                product.SellingPrice = updateProductDto.SellingPrice;
                product.MinStockLevel = updateProductDto.MinStockLevel;
                product.MaxStockLevel = updateProductDto.MaxStockLevel;
                product.IsActive = updateProductDto.IsActive;
                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var updatedProduct = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Inventory)
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                var productDto = new ProductDto
                {
                    ProductId = updatedProduct.ProductId,
                    ProductCode = updatedProduct.ProductCode,
                    ProductName = updatedProduct.ProductName,
                    Description = updatedProduct.Description,
                    CategoryId = updatedProduct.CategoryId,
                    CategoryName = updatedProduct.Category?.CategoryName,
                    UnitOfMeasure = updatedProduct.UnitOfMeasure,
                    PurchasePrice = updatedProduct.PurchasePrice,
                    SellingPrice = updatedProduct.SellingPrice,
                    MinStockLevel = updatedProduct.MinStockLevel,
                    MaxStockLevel = updatedProduct.MaxStockLevel,
                    CurrentStock = updatedProduct.Inventory.Sum(i => i.QuantityAvailable),
                    IsActive = updatedProduct.IsActive,
                    CreatedAt = updatedProduct.CreatedAt
                };

                return Ok(productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the product" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                // Check if product has any inventory or orders
                var hasInventory = await _context.Inventory.AnyAsync(i => i.ProductId == id && i.QuantityAvailable > 0);
                var hasOrders = await _context.PurchaseOrderItems.AnyAsync(poi => poi.ProductId == id) ||
                               await _context.SalesOrderItems.AnyAsync(soi => soi.ProductId == id);

                if (hasInventory || hasOrders)
                {
                    return BadRequest(new { message = "Cannot delete product with existing inventory or orders" });
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the product" });
            }
        }
    }
}
