using MVC02.Entity;

namespace MVC02.Repo.Interface
{
    public interface IPlaneRepo
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync( CancellationToken ct = default);




    }

}
