using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Management_Library.Data.Repositories;
using Management_Library.Domain.Entities;
using Management_Library.Domain.Interfaces;

namespace Management_Library.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepository;

        public AuthService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public User Login(string userName, string password)
        {
            var users = _userRepository.GetAll();

            var user = users.FirstOrDefault(u =>
                u.UserName == userName && u.Password == password);

            if (user == null)
                throw new Exception("Invalid userName or password");

            return user;
        }
    }
}
