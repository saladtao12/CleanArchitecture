using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Application.IRepositories;
using Application.IServices;
using AutoMapper;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
	public class CategoryService : ICategoryService
	{
		private readonly ILogger<CategoryService> _logger;
		private readonly ICategoryRepository _repository;
		private readonly IMapper _mapper;

		public CategoryService(ILogger<CategoryService> logger, ICategoryRepository repository, IMapper mapper)
		{
			_logger = logger;
			_repository = repository;
			_mapper = mapper;
		}

		public async Task AddCategoryAsync(CategoryNameDTO categoryDTO)
		{
			// Validation
			if (string.IsNullOrWhiteSpace(categoryDTO.Name))
			{
				throw new ArgumentException("Category name is required");
			}

			//if (string.IsNullOrWhiteSpace(categoryDTO.Slug))
			//{
			//	throw new ArgumentException("Category slug is required");
			//}

			// Check duplicate name
			var existingCategory = await _repository.GetCategoryByNameAsync(categoryDTO.Name);
			if (existingCategory != null)
			{
				throw new InvalidOperationException($"Category with name '{categoryDTO.Name}' already exists");
			}

			// Map DTO to Entity using AutoMapper (CreatedAt and IsActive auto-set)
			var category = _mapper.Map<Category>(categoryDTO);

			await _repository.AddCategoryAsync(category);
			_logger.LogInformation("Category created: {CategoryName}", category.Name);
		}

		public async Task DeleteCategoryAsync(int id)
		{
			var category = await _repository.GetCategoryByIdAsync(id);
			if (category == null)
			{
				throw new KeyNotFoundException($"Category with ID {id} not found");
			}

			await _repository.DeleteCategoryAsync(category);
			_logger.LogInformation("Category deleted: {CategoryId}", id);
		}

		public async Task EditCategoryAsync(CategoryDTO categoryDTO, int id)
		{
			// Validation
			if (string.IsNullOrWhiteSpace(categoryDTO.Name))
			{
				throw new ArgumentException("Category name is required");
			}

			if (string.IsNullOrWhiteSpace(categoryDTO.Slug))
			{
				throw new ArgumentException("Category slug is required");
			}

			var category = await _repository.GetCategoryByIdAsync(id);
			if (category == null)
			{
				throw new KeyNotFoundException($"Category with ID {id} not found");
			}

			// Check duplicate name (exclude current category)
			var existingCategory = await _repository.GetCategoryByNameAsync(categoryDTO.Name);
			if (existingCategory != null && existingCategory.Id != id)
			{
				throw new InvalidOperationException($"Category with name '{categoryDTO.Name}' already exists");
			}

			// Update properties
			category.Name = categoryDTO.Name;
			category.Slug = categoryDTO.Slug;
			category.ParentId = categoryDTO.ParentId;
			category.IsActive = categoryDTO.IsActive;

			await _repository.UpdateCategoryAsync(category);
			_logger.LogInformation("Category updated: {CategoryId}", id);
		}

		public async Task<List<CategoryNameDTO>> GetAllCategoryNamesAsync()
		{
			var categories = await _repository.GetAllCategoriesAsync();
			return _mapper.Map<List<CategoryNameDTO>>(categories);
		}

		public async Task<CategoryDTO?> GetCategoryByIdAsync(int id)
		{
			var category = await _repository.GetCategoryByIdAsync(id);
			if (category == null)
			{
				return null;
			}
			return _mapper.Map<CategoryDTO>(category);
		}

        Task<List<CategoryDTO>> ICategoryService.GetAllCategoryNamesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
