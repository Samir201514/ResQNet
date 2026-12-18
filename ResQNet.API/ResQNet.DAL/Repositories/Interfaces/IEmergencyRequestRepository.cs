using System;
using System.Collections.Generic;
using System.Text;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories.Interfaces
{
    public interface IEmergencyRequestRepository
    {
        Task<EmergencyRequest?> GetByIdAsync(int id);

        Task<List<EmergencyRequest>> GetByRequesterAsync(
            string userId);

        Task AddAsync(EmergencyRequest request);

        Task SaveChangesAsync();
    }
}