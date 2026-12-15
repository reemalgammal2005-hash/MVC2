using MVC02.Entity.ViewModel.Plan;
using MVC02.Views.Plans;

namespace MVC02.Service.Interface
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUPdate(int id , CancellationToken ct = default);
        Task<bool>UpdatePlanAsync(int id , EditPlanViewModel planVM , CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
