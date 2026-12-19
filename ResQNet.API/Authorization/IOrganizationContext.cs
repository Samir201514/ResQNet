namespace ResQNet.API.Authorization
{
    public interface IOrganizationContext
    {
        Task<int?> GetAuthorizedOrganizationIdAsync(
            bool coordinatorOnly = false);
    }
}