using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entity;
using MVC02.Entity.ViewModel.Plan;
using MVC02.Repo.classes;
using MVC02.Repo.Interface;
using MVC02.Service.Interface;
using MVC02.Views.Plans;

namespace MVC02.Controllers
{

    public class PlansController : Controller
    {
        
        private readonly IPlanService planService;

        public PlansController(IPlanService planService)
        {
            this.planService = planService;
        }


     

        #region index action
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var planVM = await planService.GetAllPlanAsync(ct);

            return View(planVM); // View(model)
        }
        #endregion



   

            #region edit plan
            [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planVM = await planService.GetPlanToUPdate(id , ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "cannote Update";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }
        #endregion

     

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid)  return View(plan);
            var planIsUpdated = await planService.UpdatePlanAsync(Id, plan, ct);
            if (planIsUpdated is true)
            {
                TempData["SuccessMassage"] = "Thes Plan Can Update";
                return RedirectToAction(nameof(Index));

            }

            ModelState.AddModelError(string.Empty, "Filed to update , try again later");
            return View(plan);
        }



        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMsg"] = "Status Changed... ";

            }
            else
            {
                TempData["ErrorMsg"] = "Failed to Change";

            }
            return RedirectToAction(nameof(Index));
        }
    }
}