using Application.DTOs.Common;
using Application.IServices;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class OrderController : ControllerBase
	{
		private readonly IOrderService _service;

		public OrderController(IOrderService service)
		{
			_service = service;
		}

		[HttpGet]
		public async Task<IActionResult> GetOrders()
		{
			var order = await _service.GetAllOrderAync();
			return Ok(order);
		}

		[HttpPost]
		public async Task<IActionResult> CreateOrder([FromBody] OrderDTO orderDTO)
		{
			await _service.AddOrderAsync(orderDTO);
			return Ok();
		}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteOrder(int id)
		{
			await _service.DeleteOrderAsync(id);
			return Ok();
		}
	}
}
