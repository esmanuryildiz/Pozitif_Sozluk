using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PozitifSozluk.Models;

namespace PozitifSozluk.Business.Abstract
{
    public interface IUserService
    {
        Task <User?> GetUserByUsernameAsync(string username);
        Task CreateUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
    }
}
