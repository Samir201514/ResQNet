namespace ResQNet.DAL.Models
{
    public class RequestAssignment
    {
        public int Id { get; set; }

        public int EmergencyRequestId { get; set; }

        public int ResponderMembershipId { get; set; }

        public string AssignedByUserId { get; set; } = string.Empty;

        public DateTimeOffset AssignedAtUtc { get; set; }
            = DateTimeOffset.UtcNow;

        public EmergencyRequest EmergencyRequest { get; set; } = null!;

        // TODO: Uncomment after Member 1 merges OrganizationMembership.
        // public OrganizationMembership ResponderMembership { get; set; } = null!;

        // TODO: Uncomment after Member 1 merges ApplicationUser.
        // public ApplicationUser AssignedBy { get; set; } = null!;
    }
}