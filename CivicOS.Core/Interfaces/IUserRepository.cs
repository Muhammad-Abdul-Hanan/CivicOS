using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Entities;

namespace CivicOS.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<IEnumerable<User>> GetAdminsAsync();
        Task<IEnumerable<User>> GetFieldAdminsAsync();

    }
}
