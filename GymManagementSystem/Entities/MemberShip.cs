using System.Buffers.Text;

namespace GymManagementSystem.Entities
{
    public class MemberShip:BaseEntity
    {
        //UseCase I Cannot (Compist_Pk [MemberId & PlanId])
        //.Because:one member Can Subscrip in same plan agin =>Dupliction
        //So You have 2_Solution => 01: 3PK [MemberId & PlanId & StartDate] -> Not Recomended Diffcult in Search
                                  //02: Create Own ID -> So MemberShip Class Inherit From BaseClass.(has Id prop) 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public Plan Plan { get; set; } = default!; //Fk from Plan Table
        public int PlanId { get; set; }

        public string Status => StartDate > DateTime.UtcNow ? "UpComing" : EndDate > DateTime.UtcNow ? "Active" : "Expierd"
;    }
}
