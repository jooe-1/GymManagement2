using GymManagement2.Domain.Dtos;
using GymManagement2.Domain.Enums;

namespace GymManagement2.Presentation.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        public CreateMemberDto ToDto() => new()
        {
            Name = Name?.Trim() ?? string.Empty,
            Email = Email?.Trim() ?? string.Empty,
            Phone = Phone?.Trim() ?? string.Empty,
            DateOfBirth = DateOfBirth,
            Gender = Gender,
            Photo = string.IsNullOrWhiteSpace(Photo) ? null : Photo.Trim(),
            City = City?.Trim() ?? string.Empty,
            Street = Street?.Trim() ?? string.Empty,
            BuildingNumber = BuildingNumber,
            Height = Height,
            Weight = Weight,
            BloodType = BloodType
        };

        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Photo { get; set; }

        public string City { get; set; } = null!;
        public string Street { get; set; } = null!;
        public int BuildingNumber { get; set; }

        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public BloodType BloodType { get; set; }
    }
}
