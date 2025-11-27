using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Domain.Entities;

namespace Application.IServices
{
	public interface IOrderService
	{
		Task <List<OrderDTO>> GetAllOrderAync();
		Task<Order?> GetOrderByIdAsync(int id);
		Task AddOrderAsync(OrderDTO orderDTO);
		Task DeleteOrderAsync(int id);
	}
}
