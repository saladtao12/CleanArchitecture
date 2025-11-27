using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Common
{
	public class CategoryDTO
	{
		public int Id { get; set; }

		public string Name { get; set; } = null!;

		public string Slug { get; set; } = null!;

		public int? ParentId { get; set; }

		public bool IsActive { get; set; }

		public DateTime CreatedAt { get; set; }
	}
	public class CategoryNameDTO
    {
        
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
    }
}
