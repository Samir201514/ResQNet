using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ResQNet.DAL.EF;
using ResQNet.DAL.Interfaces;
using ResQNet.DAL.Models;
using ResQNet.DAL.Repositories;

namespace ResQNet.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

            // Repository registrations
            services.AddScoped<IUserProfileRepository, UserProfileRepository>();
            services.AddScoped<IDisasterRepository, DisasterRepository>();
            services.AddScoped<IEmergencyRequestRepository, EmergencyRequestRepository>();
            services.AddScoped<IRequestAssignmentRepository, RequestAssignmentRepository>();
            services.AddScoped<IResourceItemRepository, ResourceItemRepository>();
            services.AddScoped<IResourceAllocationRepository, ResourceAllocationRepository>();
            services.AddScoped<IDeliveryRepository, DeliveryRepository>();

            // Organization registrations
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IMembershipRepository, MembershipRepository>();

            return services;
        }
    }
}