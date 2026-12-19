using Microsoft.Extensions.DependencyInjection;
using ResQNet.BLL.Mapping;
using ResQNet.BLL.Services;
using ResQNet.BLL.Services.Interfaces;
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
                cfg.AddProfile<ResourceMappingProfile>();
            });

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDisasterService, DisasterService>();
            // TODO: Integrate Member 1 and Member 3 validation services.
            // services.AddScoped<IRequestValidationService, RequestValidationService>();
            // services.AddScoped<IEmergencyRequestService, EmergencyRequestService>();

         
            services.AddScoped<IResourceItemService, ResourceItemService>();
            services.AddScoped<IResourceAllocationService, ResourceAllocationService>();
            services.AddScoped<IDeliveryService, DeliveryService>();

            return services;
        }
    }
}