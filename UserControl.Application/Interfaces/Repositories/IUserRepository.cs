using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Domain.Entities;

namespace UserControl.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<List<User?>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task Create(User user);
        Task Update(User user);
        Task Delete(User user);

    }
}
