
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entity;
using MVC02.Repo.Interface;
using System.Linq.Expressions;

namespace MVC02.Repo.classes
{
    public class MemberShipRepocs : IMemberShipRepo
    {
        private readonly GymDBContext dBContext;

        public MemberShipRepocs( GymDBContext dBContext)
        {
            this.dBContext = dBContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dBContext.Memberships.AnyAsync(expression, ct);
        }
    }
}
