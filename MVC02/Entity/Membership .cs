using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace MVC02.Entity
{
    public class Membership:GemyUser
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming"
                                      : EndDate > DateTime.Now ? "Active"
                                      : "Expired";
    }
}
