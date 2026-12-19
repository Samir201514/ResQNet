using System;
using System.Collections.Generic;
using System.Text;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories.Interfaces
{
    public interface IDisasterRepository
    {
        Task<DisasterEvent?> GetByIdAsync(int id);

        Task<List<DisasterEvent>> GetByOrganizationAsync(
            int organizationId);

        Task<List<DisasterEvent>> GetPublishedAsync();

        Task AddAsync(DisasterEvent disaster);

        Task UpdateAsync(DisasterEvent disaster);

        Task SaveChangesAsync();
    }
}