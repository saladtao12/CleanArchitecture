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
	public class OrderRepository : IOrderRepository
	{
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddOrderAsync(Order order)
		{
            await _context.Orders.AddAsync(order).AsTask();
            _context.SaveChanges();
        }

		public async Task DeleteOrderAsync(int id)
		{
			await _context.Orders.Where(o => o.Id == id)
                .ExecuteDeleteAsync();
            _context.SaveChanges();
        }

		public async Task<List<OrderDTO>> GetAllOrderAync()
		{
			return await _context.Orders.Select(s => new OrderDTO
			{
                Id = s.Id,
                OrderDate = s.OrderDate,
                TotalAmount = s.TotalAmount,
                ShippingAddress = s.ShippingAddress
            }).ToListAsync();
        }

		public Task<Order?> GetOrderByIdAsync(int id)
		{
			throw new NotImplementedException();
		}
	}
}
