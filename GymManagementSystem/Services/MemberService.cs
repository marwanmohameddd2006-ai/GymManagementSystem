using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories_Contract;
using GymManagementSystem.Services_Contract;
using GymManagementSystem.ViewModels.MemberViewModel;
using Member = GymManagementSystem.Entities.Member;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        #region Dependency Injection
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membershipRepository)
        { _memberRepository = memberRepository; _mapper = mapper; _membershipRepository = membershipRepository; }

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
        public async Task<bool> CreateMemberAsync(MemberCreateViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth<=DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);

            if(!isOldEnough)
                return false;

            if(await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;
               
            if(await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;


            var memberToCreate = _mapper.Map<Member>(model);

            return await _memberRepository.AddAsync(memberToCreate, ct) > 0;
        }

        public async Task<EditMemberViewModel?> GetMemberToEdit(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefualt(m => m.Id == id);
            return member is null?null:_mapper.Map<EditMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, EditMemberViewModel model, CancellationToken ct = default)
        {
            var memberToUpdate = await _memberRepository.FirstOrDefualt(m => m.Id == id, true, ct);

            if(memberToUpdate is null)
                return false;

            if(await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id))
                return false;   
            
            if(await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id))
                return false;           

            //copy the values from model(source) to memberToUpdate(destination)
            _mapper.Map(model, memberToUpdate);

            memberToUpdate.UpdatedAt = DateTime.UtcNow;

            return await _memberRepository.UpdateMemberAsync(ct)>0;

           


        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var memberToDelete = await _memberRepository.FirstOrDefualt(m => m.Id == id, true, ct);

            if (memberToDelete is null)
                return false;

            if(await _membershipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.UtcNow,ct))
                return false;


            return await _memberRepository.DeleteAsync(memberToDelete, ct) > 0;
        }
    }
}
