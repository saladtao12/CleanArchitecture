using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Application.IRepositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<UserDTO>> GetAllAsync()
		{
            return await _context.Users.Select(s => new UserDTO
            {
                Id = s.Id,
                UserName = s.UserName,
                Email = s.Email,
                FullName = s.FullName
            }).ToListAsync();
        }

        public async Task CreateUserAsync(Domain.Entities.User user)
        {
            // Kiểm tra username đã tồn tại
            var existingUserByUsername = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == user.UserName);
            if (existingUserByUsername != null)
            {
                throw new InvalidOperationException($"Username '{user.UserName}' already exists.");
            }

            // Kiểm tra email đã tồn tại
            var existingUserByEmail = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == user.Email);
            if (existingUserByEmail != null)
            {
                throw new InvalidOperationException($"Email '{user.Email}' already exists.");
            }

            // Hash password nếu chưa hash
            if (!string.IsNullOrEmpty(user.PasswordHash) && !user.PasswordHash.StartsWith("$2"))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            }

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
	}
}
