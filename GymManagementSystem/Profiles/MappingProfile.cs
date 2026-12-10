using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModel;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            #region GetAllMembersAsync
            //here we will create mapping between our domain models and view models[rules how to map]
            //Automapper will automatically map properties with (same name and type)
            CreateMap<Member, MemberViewModel>();
            //.ForMember(dest => dest.Gender, 
            //opt => opt.MapFrom(src => src.Gender.ToString())); 

            //Can we use AutoMapper to map Gender enum to string?
            //Yes, we can use AutoMapper to map Gender enum to string.
            //We can use the ForMember method to specify how to map the Gender property from the source object (Member) to the destination object (MemberViewModel).
            //We can use the MapFrom method to specify that we want to map the Gender property from the source object to the Gender property of the destination object as a string.
            #endregion

            #region GetMemberDetailsWithPlanAsync
            //var memberDetailsToReturn = new MemberDetailsViewModel()
            //{
            //    Address =$"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.City}",
            //    PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status
            //};

            CreateMap<Member, MemberDetailsViewModel>()
               .ForMember(des => des.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
               .ForMember(des => des.PlanName, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(m => m.Plan.Name).FirstOrDefault())) //Give me the first plan name of the member subscriptions
               .ForMember(des => des.MembershipStartDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
               .ForMember(des => des.MembershipEndDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
               .ForMember(des => des.MembershipStatus, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));

            //ForMember:IMappingExpression

            #endregion

            #region Create Member
            CreateMap<MemberCreateViewModel, Member>()
                   .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                   {
                       BuildingNumber = src.BuildingNumber,
                       Street = src.Street,
                       City = src.City
                   }));
            #endregion


            CreateMap<Member,EditMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<EditMemberViewModel, Member>() //Mapping Update without losing the existing(Complex Properties) object and creating a new one.
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });

        }
    }
}
