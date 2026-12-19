namespace ResQNet.API.Authorization
{
    public interface IOrganizationContext
    {
        Task<int> GetAuthorizedOrganizationIdAsync(int organizationId, bool coordinatorOnly = false);
    }
}