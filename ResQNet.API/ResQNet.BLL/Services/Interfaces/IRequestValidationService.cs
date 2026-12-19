using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Services.Interfaces
{
    public interface IRequestValidationService
    {
        Task<bool> ResourceBelongsToOrganizationAsync(
            int resourceItemId, int organizationId);

        Task<bool> IsActiveResponderAsync(
            int membershipId, int organizationId);
    }
}