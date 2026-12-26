using GymManagement2.Domain.Enums;

namespace GymManagement2.Presentation.ViewModels.Members
{
    public class MemberIndexViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? PhotoUrl { get; set; } = null!;
        public DateOnly JoinDate { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = null!;

        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public int BuildingNumber { get; set; }

        // "active" | "expiring" | "expired" | "none"
        public string MembershipStatus { get; set; } = "none";
        public string? CurrentPlanName { get; set; }
        public DateTime? MembershipStartDate { get; set; }
        public DateTime? MembershipEndDate { get; set; }

        public decimal? HeightCm { get; set; }
        public decimal? WeightKg { get; set; }
        public string? BloodType { get; set; }
        public int BookingsCount { get; set; }


    }
}
