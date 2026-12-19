using Microsoft.Extensions.DependencyInjection;
using ResQNet.BLL.Interfaces;
using ResQNet.BLL.Mapper;
using ResQNet.BLL.Mapping;
using ResQNet.BLL.Services;
using ResQNet.DAL;

namespace ResQNet.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);

            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<UserOrganizationMappingProfile>();
                cfg.AddProfile<ResourceMappingProfile>();
            });

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IMembershipService, MembershipService>();
            services.AddScoped<IOrganizationAccessService, OrganizationAccessService>();
            services.AddScoped<IDisasterService, DisasterService>();
            services.AddScoped<IRequestValidationService, RequestValidationService>();
            services.AddScoped<IEmergencyRequestService, EmergencyRequestService>();
            services.AddScoped<IResourceItemService, ResourceItemService>();
            services.AddScoped<IResourceAllocationService, ResourceAllocationService>();
            services.AddScoped<IDeliveryService, DeliveryService>();

            return services;
        }
    }
}