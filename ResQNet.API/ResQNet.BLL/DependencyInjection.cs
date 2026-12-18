using Microsoft.Extensions.DependencyInjection;
using ResQNet.BLL.Services;
using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDisasterService, DisasterService>();
            // TODO: Integrate Member 1 and Member 3 validation services.
            // services.AddScoped<IRequestValidationService, RequestValidationService>();
            // services.AddScoped<IEmergencyRequestService, EmergencyRequestService>();
            return services;
        }
    }
}