using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.PlanViewModel
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Plan Description is Required")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Plan Description Must Be Between 10 and 200 Characters")]
        //Max and Min is Appliction Level Validation, It is not Database Level Validation
        public string PlanDescription { get; set; } = default!;

        [Required(ErrorMessage = "Plan Duration is Required")]
        [Range(1, 365, ErrorMessage = "Plan Duration Must Be Between 1 and 365 Days")]
        [Display(Name = "Duration [Days]")]
        public int PlanDurationDayes { get; set; }

        [Required(ErrorMessage = "Plan Price is Required")]
        [Range(1, 10000, ErrorMessage = "Plan Price Must Be Between 1 and 10000 EGP")]
        [Display(Name = "Price [EGP]")]
        public decimal PlanPrice { get; set; }
    }
}
