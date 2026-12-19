using Microsoft.EntityFrameworkCore;
using ResQNet.DAL.Models;

namespace ResQNet.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<DisasterEvent> DisasterEvents { get; set; }

        public DbSet<EmergencyRequest> EmergencyRequests { get; set; }

        public DbSet<RequestAssignment> RequestAssignments { get; set; }
        public DbSet<ResourceItem> ResourceItems { get; set; }
        public DbSet<ResourceAllocation> ResourceAllocations { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // TODO: Uncomment after Member 1 merges Organization.
            // modelBuilder.Entity<DisasterEvent>()
            //     .HasOne(d => d.Organization)
            //     .WithMany()
            //     .HasForeignKey(d => d.OrganizationId)
            //     .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmergencyRequest>()
                .HasOne(r => r.DisasterEvent)
                .WithMany(d => d.EmergencyRequests)
                .HasForeignKey(r => r.DisasterEventId)
                .OnDelete(DeleteBehavior.Restrict);

            // TODO: Uncomment after Member 1 merges ApplicationUser.
            // modelBuilder.Entity<EmergencyRequest>()
            //     .HasOne(r => r.Requester)
            //     .WithMany()
            //     .HasForeignKey(r => r.RequesterUserId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // TODO: Uncomment after Member 3 merges ResourceItem.
            // modelBuilder.Entity<EmergencyRequest>()
            //     .HasOne(r => r.ResourceItem)
            //     .WithMany()
            //     .HasForeignKey(r => r.ResourceItemId)
            //     .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequestAssignment>()
                .HasOne(a => a.EmergencyRequest)
                .WithOne(r => r.Assignment)
                .HasForeignKey<RequestAssignment>(
                    a => a.EmergencyRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            // TODO: Uncomment after Member 1 merges OrganizationMembership.
            // modelBuilder.Entity<RequestAssignment>()
            //     .HasOne(a => a.ResponderMembership)
            //     .WithMany()
            //     .HasForeignKey(a => a.ResponderMembershipId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // TODO: Uncomment after Member 1 merges ApplicationUser.
            // modelBuilder.Entity<RequestAssignment>()
            //     .HasOne(a => a.AssignedBy)
            //     .WithMany()
            //     .HasForeignKey(a => a.AssignedByUserId)
            //     .OnDelete(DeleteBehavior.Restrict);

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

            modelBuilder.Entity<RequestAssignment>()
                .HasIndex(a => a.EmergencyRequestId)
                .IsUnique();
            // TODO (Uncomment after Member 1 merges Organization model)
            // modelBuilder.Entity<ResourceItem>()
            //     .HasOne(r => r.Organization)
            //     .WithMany()
            //     .HasForeignKey(r => r.OrganizationId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // ResourceItem validation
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

            // TODO (Uncomment after Member 2 merges EmergencyRequest model)
            // modelBuilder.Entity<ResourceAllocation>()
            //     .HasOne(a => a.EmergencyRequest)
            //     .WithOne()
            //     .HasForeignKey<ResourceAllocation>(a => a.EmergencyRequestId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // One allocation per emergency request
            modelBuilder.Entity<ResourceAllocation>()
                .HasIndex(a => a.EmergencyRequestId)
                .IsUnique();

            // TODO (Uncomment after Member 1 merges ApplicationUser model)
            // modelBuilder.Entity<ResourceAllocation>()
            //     .HasOne(a => a.AllocatedBy)
            //     .WithMany()
            //     .HasForeignKey(a => a.AllocatedByUserId)
            //     .OnDelete(DeleteBehavior.Restrict);

            // Delivery -> ResourceAllocation (One-to-One)
            modelBuilder.Entity<Delivery>()
                .HasOne(d => d.ResourceAllocation)
                .WithOne(a => a.Delivery)
                .HasForeignKey<Delivery>(d => d.ResourceAllocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // One delivery per allocation
            modelBuilder.Entity<Delivery>()
                .HasIndex(d => d.ResourceAllocationId)
                .IsUnique();

            // Delivery note length
            modelBuilder.Entity<Delivery>()
                .Property(d => d.DeliveryNote)
                .HasMaxLength(500);
        }
    }
}