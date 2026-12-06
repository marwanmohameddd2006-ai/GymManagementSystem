namespace GymManagementSystem.ViewModels.MemberViewModel
{
    public class MemberDetailsViewModel: MemberViewModel
    {
        //Q:Why Creat Class for details ViewModel?
        //ANS:Data in this class is different from MemberViewModel class,
        //    so we need to create a new class for details view model

        
        public string? PlanName { get; set; } = default!;
        public string? MembershipStatus { get; set; } = default!;
        public string? MembershipStartDate { get; set; } = default!;
        public string? MembershipEndDate { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;

    }
}
