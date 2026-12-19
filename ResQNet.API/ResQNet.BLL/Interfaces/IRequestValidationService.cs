using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL.Interfaces
{
    public interface IRequestValidationService
    {
        Task<bool> ResourceBelongsToOrganizationAsync(
            int resourceItemId, int organizationId);

        Task<bool> IsActiveResponderAsync(
            int membershipId, int organizationId);
    }
}