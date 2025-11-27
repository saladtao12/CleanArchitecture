using Application.DTOs.Common;
using Application.DTOs.Product;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			// User mappings
			CreateMap<User, UserDTO>()
				.ReverseMap()
				.ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
				.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

			// Category mappings
			CreateMap<Category, CategoryNameDTO>().ReverseMap();
				//.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
				//.ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

			// Product mappings
			CreateMap<Product, DTOs.Product.ProductDTO>()
				.ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
				.ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ProductImages));

			CreateMap<ProductImage, ProductImageDTO>();
			// Order mappings
			//CreateMap<Order, OrderDTO>()
			//	.ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Username : null))
			//	.ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));
		}
	}
}
