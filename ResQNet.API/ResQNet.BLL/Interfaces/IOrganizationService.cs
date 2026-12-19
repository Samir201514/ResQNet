using ResQNet.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Interfaces
{
    public interface IOrganizationService
    {
        Task<Organization> CreateAsync(
            string userId,
            string name,
            string? description,
            string? country);

        Task<Organization> GetByIdAsync(
            int organizationId,
            string userId);

        Task<List<Organization>> GetMyOrganizationsAsync(
            string userId);

        Task<Organization> UpdateAsync(
            int organizationId,
            string userId,
            string name,
            string? description,
            string? country);
    }
}