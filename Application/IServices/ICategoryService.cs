using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Domain.Entities;

namespace Application.IServices
{
	public interface ICategoryService
	{
		Task<List<CategoryDTO>> GetAllCategoryNamesAsync();
		Task<CategoryDTO?> GetCategoryByIdAsync(int id);
		Task AddCategoryAsync(CategoryNameDTO categoryDTO);
		Task DeleteCategoryAsync(int id);
		Task EditCategoryAsync(CategoryDTO categoryDTO, int id);
	}
}
