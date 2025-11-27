using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Application.IRepositories;
using Application.IRepository;
using Application.IServices;
using Application.IServices.ExternalServices;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories
{
	public class OrderService : IOrderService
	{
		private readonly ILogger<OrderService> _logger;
		private readonly IOrderRepository _repository;
		
		private readonly IMapper _mapper;

		public OrderService(ILogger<OrderService> logger, IOrderRepository repository, IMapper mapper)
		{
			_logger = logger;
			_repository = repository;
			
			_mapper = mapper;
		}
		public Task AddOrderAsync(OrderDTO orderDTO)
		{
			var order1 = new Order
			{
				ShippingAddress = orderDTO.ShippingAddress,
				TotalAmount = orderDTO.TotalAmount,
				OrderDate = DateTime.UtcNow
			};
			_logger.LogInformation($"Adding order with total amount: {order1.TotalAmount}");
			return _repository.AddOrderAsync(order1);
		}

		public async Task DeleteOrderAsync(int id)
		{
			await _repository.DeleteOrderAsync(id);
		}

		public Task<List<OrderDTO>> GetAllOrderAync()
		{
			return _repository.GetAllOrderAync();
		}

		public Task<Order?> GetOrderByIdAsync(int id)
		{
			throw new NotImplementedException();
		}
	}
}
