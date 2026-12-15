using Microsoft.EntityFrameworkCore;

namespace MVC02.Entity
{
    [Owned]
    public class Address
    {
        public string BuildingNumber { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
    }
}
