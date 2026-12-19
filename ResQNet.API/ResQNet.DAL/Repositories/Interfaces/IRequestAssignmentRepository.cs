using System;
using System.Collections.Generic;
using System.Text;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.Repositories.Interfaces
{
    public interface IRequestAssignmentRepository
    {
        Task<RequestAssignment?> GetByRequestIdAsync(
            int requestId);

        Task AddAsync(RequestAssignment assignment);

        Task SaveChangesAsync();
    }
}