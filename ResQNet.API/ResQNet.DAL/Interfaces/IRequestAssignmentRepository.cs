using ResQNet.DAL.Models;

namespace ResQNet.DAL.Interfaces
{
    public interface IRequestAssignmentRepository
    {
        Task<RequestAssignment?> GetByRequestIdAsync(int requestId);

        Task AddAsync(RequestAssignment assignment);

        Task SaveChangesAsync();
    }
}