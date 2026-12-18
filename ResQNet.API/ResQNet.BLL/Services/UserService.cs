using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task CreateUser(User user)
        {
            await _repo.CreateUser(user);
        }

    }
}