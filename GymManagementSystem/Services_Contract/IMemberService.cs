using GymManagementSystem.ViewModels.MemberViewModel;

namespace GymManagementSystem.Services_Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int Id, CancellationToken ct = default);
    }
}
