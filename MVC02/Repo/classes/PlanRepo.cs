using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entity;
using MVC02.Repo.Interface;
using System.Linq.Expressions;

namespace MVC02.Repo.classes
{
    public class PlanRepo : IPlaneRepo
    {
        private readonly GymDBContext dbContext;
        public PlanRepo(GymDBContext dbContext)
        {
            this.dbContext = dbContext;
        }


        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync(ct);

        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id], cancellationToken : ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }


        }
    }
}
