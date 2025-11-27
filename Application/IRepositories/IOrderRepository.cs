using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Domain.Entities;

namespace Application.IRepositories
{
	public interface IOrderRepository
	{
		Task<List<OrderDTO>> GetAllOrderAync();
		Task<Order?> GetOrderByIdAsync(int id);
		Task AddOrderAsync(Order order);
		Task DeleteOrderAsync(int id);
	}
}
