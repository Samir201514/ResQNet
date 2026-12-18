using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetUsers();

        Task CreateUser(User user);

    }
}
