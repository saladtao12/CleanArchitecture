using Application.DTOs.Common;
using Application.IServices;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CategoryController : ControllerBase
	{
		private readonly ICategoryService _service;

		public CategoryController(ICategoryService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetCategories()
		{
			var categories = await _service.GetAllCategoryNamesAsync();
			return Ok(categories);
		}

		[HttpPost]
		public async Task<IActionResult> AddCategory([FromBody] CategoryNameDTO categoryDTO)
		{
			await _service.AddCategoryAsync(categoryDTO);
			return CreatedAtAction(nameof(FindCategoryById), new { id = categoryDTO.Name }, categoryDTO);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteCategory(int id)
		{
			await _service.DeleteCategoryAsync(id);
			return NoContent();
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> FindCategoryById(int id)
		{
			var category = await _service.GetCategoryByIdAsync(id);
			if (category == null)
			{
				throw new KeyNotFoundException($"Category with ID {id} not found");
			}
			return Ok(category);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDTO categoryDTO)
		{
			await _service.EditCategoryAsync(categoryDTO, id);
			var updatedCategory = await _service.GetCategoryByIdAsync(id);
			return Ok(updatedCategory);
		}
	}
}
