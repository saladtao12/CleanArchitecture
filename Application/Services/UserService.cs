using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Application.IRepositories;
using Application.IServices;
using AutoMapper;
using Domain.Entities;

namespace Application.Services
{
	public class UserService : IUserService
	{
		private readonly IUserRepository _userRepository;
		private readonly IMapper _mapper;

		public UserService(IUserRepository userRepository, IMapper mapper)
		{
			_userRepository = userRepository;
			_mapper = mapper;
		}

		public async Task CreateUserAsync(UserDTO userDTO)
		{
			var user = _mapper.Map<User>(userDTO);
			await _userRepository.CreateUserAsync(user);
		}

		public Task<List<UserDTO>> GetAllAsync()
		{
			return _userRepository.GetAllAsync();	
		}
	}
}
