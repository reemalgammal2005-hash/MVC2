using static System.Collections.Specialized.BitVector32;

namespace MVC02.Entity
{
    public class Trainer:GemyUser
    {
        public DateTime HireDate { get; set; }
        public string Specialties { get; set; } 

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
