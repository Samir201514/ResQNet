using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.EF;
using ResQNet.DAL.Repositories;
using ResQNet.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResQNet.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDisasterRepository, DisasterRepository>();

            services.AddScoped<IEmergencyRequestRepository, EmergencyRequestRepository>();

            services.AddScoped<IRequestAssignmentRepository, RequestAssignmentRepository>();
            return services;
        }
    }
}