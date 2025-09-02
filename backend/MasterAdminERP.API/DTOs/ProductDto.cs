namespace MasterAdminERP.API.DTOs
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal? PurchasePrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public int CurrentStock { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateProductDto
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? CategoryId { get; set; }
        public string UnitOfMeasure { get; set; } = "PCS";
        public decimal? PurchasePrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public int MinStockLevel { get; set; } = 0;
        public int MaxStockLevel { get; set; } = 0;
    }

    public class UpdateProductDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? CategoryId { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public decimal? PurchasePrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public int MinStockLevel { get; set; }
        public int MaxStockLevel { get; set; }
        public bool IsActive { get; set; }
    }
}
