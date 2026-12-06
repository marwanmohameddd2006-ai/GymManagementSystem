using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Repositories_Contract;
using GymManagementSystem.Services_Contract;
using GymManagementSystem.ViewModels.MemberViewModel;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        #region Dependency Injection
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, IMapper mapper) 
        { _memberRepository = memberRepository; _mapper = mapper;} 
        #endregion

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =  await _memberRepository.GetAllMembersAsync(ct);
            //return members.Select
            //(
            //    m => new MemberViewModel()
            //    {
            //        Id = m.Id,
            //        Name = m.Name,
            //        Email = m.Email,
            //        Phone = m.Phone,
            //        Gender = m.Gender.ToString()
            //    }

            //);

            //Convert the list of members to a list of MemberViewModel using AutoMapper
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int Id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(Id, now,ct);

            if (member is null)
                return null;

            //var memberDetailsToReturn = new MemberDetailsViewModel()
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.City}",
            //    PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status

            //};
            return _mapper.Map<MemberDetailsViewModel>(member);


        }
    }
}
