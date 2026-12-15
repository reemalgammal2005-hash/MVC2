using MVC02.Entity;
using System.Linq.Expressions;

namespace MVC02.Repo.Interface
{
    public interface IMemberShipRepo
    {
        Task<bool> AnyAsync(
       Expression<Func<Membership, bool>> expression,
       CancellationToken ct = default
   );
    }
}
