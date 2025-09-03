using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PozitifSozluk.Business.Abstract;
using PozitifSozluk.DataAccess.Abstract;
using PozitifSozluk.Models;

namespace PozitifSozluk.Business.Abstract
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        public UserService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task CreateUserAsync(User user)
        {
            await _userRepository.AddAsync(user); ;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            // UserRepository'de FindOneAsync metodu var, onu kullanıyoruz
            return await _userRepository.FindOneAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _userRepository.FindOneAsync(u => u.Username == username);
        }
    }
}
