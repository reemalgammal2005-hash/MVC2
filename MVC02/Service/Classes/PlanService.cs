using MVC02.Entity;
using MVC02.Entity.ViewModel.Plan;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;
using MVC02.Service.Interface;
using MVC02.Views.Plans;
using System.Numerics;

namespace MVC02.Service.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlaneRepo planeRepo;
        private readonly IMemberShipRepo memberShipRepo;




        public PlanService(IPlaneRepo planeRepo, IMemberShipRepo memberShipRepo)
        {
            this.planeRepo = planeRepo;
            this.memberShipRepo = memberShipRepo;
        }


        public async Task<EditPlanViewModel?> GetPlanToUPdate(int id, CancellationToken ct = default)
        {
            var plan = await planeRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive) return null;
            var HasMemberships = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (HasMemberships) return null;
            EditPlanViewModel viewModel = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return viewModel;


                }



        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {

            var plan = await planeRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var HasMemberships = await memberShipRepo.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now);
            if (HasMemberships) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await planeRepo.UpdateAsync(ct) > 0;
        }


        
        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel planVM, CancellationToken ct = default)
        {
            var planDB = await planeRepo.GetByIdAsync(id , ct);
            if (planDB is null  || !planDB.IsActive) return false ;
            
            var HasMemberships = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
                return false;
            planDB.Price = planVM.Price;
            planDB.DurationDays = planVM.DurationDays;
            planDB.Description = planVM.Description;
            planDB.UpdatedAt = DateTime.Now;
            var result = await planeRepo.UpdateAsync(ct);
            if (result > 0)
                  return true;
              return false;
          
        }



        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planeRepo.GetAllAsync();

            var plansVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return plansVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUPdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await  planeRepo.GetByIdAsync(id);
            if (plan is null || !plan.IsActive) return null;
            

            var HasMemberships = await memberShipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description= plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return planVM;
        }

    }
}
