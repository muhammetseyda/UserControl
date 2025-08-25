using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Interfaces.Repositories;
using UserControl.Domain.Entities;
using UserControl.Infrasturucture.Context;

namespace UserControl.Infrasturucture.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Create(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

        }

        public async Task<List<User?>> GetAllAsync()
        {
            var result = await _context.Users.ToListAsync();
            return result;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var result = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            return result;
        }

        public async Task Update(User user)
        {
            var result = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (result != null)
            {
                result.Ad = user.Ad;
                result.Soyad = user.Soyad;
                result.Mail = user.Mail;
                result.Adresi = user.Adresi;
                await _context.SaveChangesAsync();
            }
        }
    }
}
