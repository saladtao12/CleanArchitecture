using Application.DTOs.Product;
using Application.IRepository;
using Application.IServices.ExternalServices;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using static Domain.Constants.MessageConstant;

namespace Application.Services
{
	public class ProductService : IProductService
	{
		private readonly ILogger<ProductService> _logger;
		private readonly IProductRepository _repository;
		private readonly IService1 _service1;
		private readonly IMapper _mapper;

		public ProductService(ILogger<ProductService> logger, IProductRepository repository, IService1 service1, IMapper mapper)
		{
			_logger = logger;
			_repository = repository;
			_service1 = service1;
			_mapper = mapper;
		}

		public async Task<ProductDTO?> GetProductAsync(int id)
		{
			_logger.LogError($"GetProductAsync id: {id}");

			var product = await _repository.GetByIdAsync(id);

			if (product == null) throw new KeyNotFoundException(CommonMessage.NOT_FOUND);

			return _mapper.Map<ProductDTO>(product);
		}

		public async Task<List<ProductDTO>> GetAllProductsAsync()
		{
			var products = await _repository.GetAllAsync();
			return _mapper.Map<List<ProductDTO>>(products);
		}

		public async Task AddProductAsync(string name, decimal price)
		{
			var product = new Product
			{
				Name = name,
				Price = price,
				Slug = name.ToLower().Replace(" ", "-"),
				IsActive = true,
				CreatedAt = DateTime.UtcNow
			};
			await _repository.AddAsync(product);
		}
    }
}

