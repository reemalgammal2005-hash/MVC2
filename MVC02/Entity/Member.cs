namespace MVC02.Entity
{
    public class Member:GemyUser
    {
        public string? Photo { get; set; }
        public DateTime JoinDate { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    }
}
