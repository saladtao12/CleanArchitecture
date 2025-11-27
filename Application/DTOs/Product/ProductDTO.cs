namespace Application.DTOs.Product
{
	public class ProductDTO
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string Slug { get; set; } = string.Empty;
		public string? Description { get; set; }
		public decimal Price { get; set; }
		public int Stock { get; set; }
		public int CategoryId { get; set; }
		public string? CategoryName { get; set; }
		public bool IsActive { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
		public List<ProductImageDTO>? Images { get; set; }
	}

	public class ProductImageDTO
	{
		public int Id { get; set; }
		public string FilePath { get; set; } = string.Empty;
		public string FileName { get; set; } = string.Empty;
		public string? ContentType { get; set; }
		public bool IsPrimary { get; set; }
	}
}
