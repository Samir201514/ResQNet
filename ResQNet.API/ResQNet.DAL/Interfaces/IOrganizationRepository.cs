using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL.Interfaces
{
    public interface IOrganizationRepository
    {
        Task<Organization?> GetByIdAsync(int id);

        Task<List<Organization>> GetByUserIdAsync(string userId);

        Task<Organization> CreateWithAdminAsync( Organization organization, OrganizationMembership membership);
        
        Task<Organization> UpdateAsync(Organization organization);
    }
}