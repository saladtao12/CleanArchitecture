using Application.DTOs.Product;
using Application.IRepository;
using Domain.Entities;

namespace Application.Services
{
    public interface IProductService
    {
        Task<ProductDTO?> GetProductAsync(int id);
        Task<List<ProductDTO>> GetAllProductsAsync();
        //Task AddProductAsync(string name, decimal price);
    }
}


