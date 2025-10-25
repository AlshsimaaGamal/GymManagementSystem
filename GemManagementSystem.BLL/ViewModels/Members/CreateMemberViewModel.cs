using GymManagementSystem.DAL.Entities.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.BLL.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name must not exceed 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Profile photo is required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Invalid Egyptian phone number format.")]
        public string Phone { get; set; } = null!;

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Building Number is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Building Number must be a positive integer.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(100, ErrorMessage = "Street must not exceed 100 characters.")]
        public string Streat { get; set; } = null!;


        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, ErrorMessage = "City must not exceed 100 characters.")]
        public string City { get; set; } = null!;


        [Required(ErrorMessage = "Height is required.")]
        [Range(30, 300, ErrorMessage = "Height must be between 30 and 300 cm.")]
        public decimal Height { get; set; }


        [Required(ErrorMessage = "Weight is required.")]
        [Range(20, 500, ErrorMessage = "Weight must be between 20 and 500 kg.")]
        public decimal Weight { get; set; }


        [Required(ErrorMessage = "Blood Type is required.")]
        public string BloodType { get; set; } = null!;

        [Required(ErrorMessage = "Note is required.")]
        [StringLength(1000, ErrorMessage = "Note must not exceed 1000 characters.")]
        public string Note { get; set; } = null!;
    }
}