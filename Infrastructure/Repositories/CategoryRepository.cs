using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Application.IRepositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
	internal class CategoryRepository : ICategoryRepository
	{
		private readonly AppDbContext _context;

		public CategoryRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task AddCategoryAsync(Category category)
		{
			await _context.Categories.AddAsync(category);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteCategoryAsync(Category category)
		{
			_context.Categories.Remove(category);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateCategoryAsync(Category category)
		{
			_context.Categories.Update(category);
			await _context.SaveChangesAsync();
		}

		public async Task<List<Category>> GetAllCategoriesAsync()
		{
			return await _context.Categories
				.Where(c => c.IsActive)
				.OrderBy(c => c.Name)
				.ToListAsync();
		}

		public async Task<Category?> GetCategoryByIdAsync(int id)
		{
			return await _context.Categories
				.FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task<Category?> GetCategoryByNameAsync(string name)
		{
			return await _context.Categories
				.FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
		}
	}
}
