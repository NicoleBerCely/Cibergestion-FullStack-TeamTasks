using NpsSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NpsSystem.Application
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task UpdateAsync(User user);
    }
}
