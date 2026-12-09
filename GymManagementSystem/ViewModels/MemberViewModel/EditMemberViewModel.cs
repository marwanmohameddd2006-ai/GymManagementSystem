using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberViewModel
{
    public class EditMemberViewModel
    {
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email at max 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is required.")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid phone number format.")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000.")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; } = default!;

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces.")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is required.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 200 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces.")]
        public string Street { get; set; } = default!;

    }
}
