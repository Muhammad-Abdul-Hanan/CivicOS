using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Entities;
using CivicOS.Core.Enums;
using CivicOS.Core.Interfaces;
using CivicOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CivicOS.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetAdminsAsync()
        {
            return await _context.Users
                .Where(u => u.Role == UserRole.Admin || u.Role == UserRole.SuperAdmin)
                .ToListAsync();
        }
        public async Task<IEnumerable<User>> GetFieldAdminsAsync()
        {
            return await _context.Users
                .Where(u => u.Role == UserRole.Admin && u.IsActive)
                .ToListAsync();
        }
    }
}
