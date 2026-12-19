namespace ResQNet.BLL.Interfaces
{
    public interface IOrganizationAccessService
    {
        Task<int> GetAuthorizedOrganizationIdAsync(string userId, int organizationId, bool coordinatorOnly = false); 
    }
}