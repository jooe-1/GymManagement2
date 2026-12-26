using GymManagement2.Domain.Dtos;
using GymManagement2.Domain.Enums;
using GymManagement2.Domain.Interfaces;
using GymManagement2.Presentation.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GymManagement2.Presentation.Controllers
{
    public class MembersController(IMemberService memberService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var membersDtos = await memberService.GetAllAsync();

            List<MemberIndexViewModel> viewModels = membersDtos.Select(dto => new MemberIndexViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                PhotoUrl = dto.PhotoUrl,
                JoinDate = dto.JoinDate,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                City = dto.City,
                Street = dto.Street,
                BuildingNumber = dto.BuildingNumber,
                MembershipStatus = dto.MembershipStatus,
                CurrentPlanName = dto.CurrentPlanName,
                MembershipStartDate = dto.MembershipStartDate,
                MembershipEndDate = dto.MembershipEndDate,
                HeightCm = dto.HeightCm,
                WeightKg = dto.WeightKg,
                BloodType = dto.BloodType,
                BookingsCount = dto.BookingsCount
            }).ToList();

            return View(viewModels);
        }




        public IActionResult Create()
        {
            return View(new CreateMemberViewModel
            {
                DateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddYears(-20)),
                Gender = Gender.Male
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel vm, CancellationToken ct)
        {
            var name = vm.Name?.Trim() ?? string.Empty;
            var email = vm.Email?.Trim() ?? string.Empty;
            var phone = vm.Phone?.Trim() ?? string.Empty;
            var city = vm.City?.Trim() ?? string.Empty;
            var street = vm.Street?.Trim() ?? string.Empty;
            var photo = string.IsNullOrWhiteSpace(vm.Photo) ? null : vm.Photo.Trim();

            // Limits mirror UserConfiguration/MemberConfiguration/HealthRecordConfiguration.
            // Drop binding's implicit "required" errors so only our messages show.
            foreach (var key in new[] { nameof(CreateMemberViewModel.Name), nameof(CreateMemberViewModel.Email), nameof(CreateMemberViewModel.Phone), nameof(CreateMemberViewModel.City), nameof(CreateMemberViewModel.Street), nameof(CreateMemberViewModel.BloodType) })
            {
                ModelState.Remove(key);
            }

            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Name), "Name is required and must be 100 characters or less.");
            }

            if (string.IsNullOrWhiteSpace(email) || email.Length > 100 ||
                !new EmailAddressAttribute().IsValid(email))
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Email), "Enter a valid email address (100 characters or less).");
            }

            if (!Regex.IsMatch(phone, "^01[0125][0-9]{8}$"))
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Phone), "Enter a valid Egyptian phone number (11 digits starting with 010, 011, 012 or 015).");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (vm.DateOfBirth == default || vm.DateOfBirth > today || vm.DateOfBirth.Year < 1900)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.DateOfBirth), "Enter a valid date of birth.");
            }

            if (!Enum.IsDefined(vm.Gender))
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Gender), "Select a gender.");
            }

            if (string.IsNullOrWhiteSpace(city) || city.Length > 100)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.City), "City is required and must be 100 characters or less.");
            }

            if (string.IsNullOrWhiteSpace(street) || street.Length > 100)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Street), "Street is required and must be 100 characters or less.");
            }

            if (vm.BuildingNumber < 1)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.BuildingNumber), "Building number must be at least 1.");
            }

            if (photo is not null && photo.Length > 700)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Photo), "Photo URL must be 700 characters or less.");
            }

            // Health limits mirror HealthRecordConfiguration (precision 5,2 + CK > 0)
            if (vm.Height <= 0 || vm.Height > 999.99m)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Height), "Height must be greater than 0 and at most 999.99 cm.");
            }

            if (vm.Weight <= 0 || vm.Weight > 999.99m)
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Weight), "Weight must be greater than 0 and at most 999.99 kg.");
            }

            if (!Enum.IsDefined(vm.BloodType))
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.BloodType), "Select a blood type.");
            }

            if (!string.IsNullOrWhiteSpace(email) &&
                await memberService.EmailExistsAsync(email, ct))
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Email), "This email is already registered to another member.");
            }

            if (!string.IsNullOrWhiteSpace(phone) &&
                await memberService.PhoneExistsAsync(phone, ct))
            {
                ModelState.AddModelError(nameof(CreateMemberViewModel.Phone), "This phone number is already registered to another member.");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            CreateMemberDto dto = vm.ToDto();
            await memberService.CreateAsync(dto, ct);
            TempData["Toast"] = "Member added successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
