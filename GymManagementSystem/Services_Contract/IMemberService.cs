using GymManagementSystem.ViewModels.MemberViewModel;

namespace GymManagementSystem.Services_Contract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int Id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(MemberCreateViewModel model, CancellationToken ct = default);

        Task<EditMemberViewModel?>GetMemberToEdit(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, EditMemberViewModel model, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id,CancellationToken ct = default);
    }
}
