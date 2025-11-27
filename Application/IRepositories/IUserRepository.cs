using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs.Common;
using Domain.Entities;

namespace Application.IRepositories
{
    public interface IUserRepository
    {
        Task<List<UserDTO>> GetAllAsync();
        Task CreateUserAsync(User user);
	}
}
