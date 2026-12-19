using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.EF
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<OrganizationMembership> OrganizationMemberships { get; set; }
        public DbSet<DisasterEvent> DisasterEvents { get; set; }
        public DbSet<EmergencyRequest> EmergencyRequests { get; set; }
        public DbSet<RequestAssignment> RequestAssignments { get; set; }
        public DbSet<ResourceItem> ResourceItems { get; set; }
        public DbSet<ResourceAllocation> ResourceAllocations { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserProfile>()
                .HasIndex(p => p.UserId)
                .IsUnique();

            modelBuilder.Entity<UserProfile>()
                .HasOne(p => p.User)
                .WithOne(u => u.Profile)
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Organization>()
                .HasOne(o => o.CreatedByUser)
                .WithMany()
                .HasForeignKey(o => o.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrganizationMembership>()
                .HasIndex(m => new { m.OrganizationId, m.UserId })
                .IsUnique();

            modelBuilder.Entity<OrganizationMembership>()
                .HasOne(m => m.Organization)
                .WithMany(o => o.Memberships)
                .HasForeignKey(m => m.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrganizationMembership>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrganizationMembership>()
                .Property(m => m.Role)
                .HasConversion<string>();

            modelBuilder.Entity<EmergencyRequest>()
                .HasOne(r => r.DisasterEvent)
                .WithMany(d => d.EmergencyRequests)
                .HasForeignKey(r => r.DisasterEventId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignment>()
                .HasOne(a => a.EmergencyRequest)
                .WithOne(r => r.Assignment)
                .HasForeignKey<RequestAssignment>(a => a.EmergencyRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DisasterEvent>()
                .Property(d => d.Title)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<DisasterEvent>()
                .Property(d => d.Location)
                .HasMaxLength(250)
                .IsRequired();

            modelBuilder.Entity<EmergencyRequest>()
                .Property(r => r.DeliveryAddress)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<EmergencyRequest>()
                .HasIndex(r => r.Status);

            modelBuilder.Entity<EmergencyRequest>()
                .HasOne(r => r.Requester)
                .WithMany()
                .HasForeignKey(r => r.RequesterUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignment>()
                .HasOne(a => a.AssignedBy)
                .WithMany()
                .HasForeignKey(a => a.AssignedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ResourceAllocation>()
                .HasOne(a => a.AllocatedBy)
                .WithMany()
                .HasForeignKey(a => a.AllocatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<RequestAssignment>()
                .HasIndex(a => a.EmergencyRequestId)
                .IsUnique();

            modelBuilder.Entity<ResourceItem>()
                .Property(r => r.Name)
                .HasMaxLength(150)
                .IsRequired();

            modelBuilder.Entity<ResourceItem>()
                .Property(r => r.Unit)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<ResourceItem>()
                .HasIndex(r => new { r.OrganizationId, r.Name });

            modelBuilder.Entity<ResourceAllocation>()
                .HasIndex(a => a.EmergencyRequestId)
                .IsUnique();

            modelBuilder.Entity<Delivery>()
                .HasOne(d => d.ResourceAllocation)
                .WithOne(a => a.Delivery)
                .HasForeignKey<Delivery>(d => d.ResourceAllocationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Delivery>()
                .HasIndex(d => d.ResourceAllocationId)
                .IsUnique();

            modelBuilder.Entity<Delivery>()
                .Property(d => d.DeliveryNote)
                .HasMaxLength(500);
        }
    }
}