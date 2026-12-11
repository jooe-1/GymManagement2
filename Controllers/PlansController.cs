using GymManagement2.Domain.Entities;
using GymManagement2.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace GymManagement2.Controllers
{
    public class PlansController(IPlanRepository planRepository):Controller
    {

        
        
        public async Task<IActionResult>Index()
        {
            var plans = await planRepository.GetAll();
            return  View(plans);
        }
        public async Task<IActionResult>Details(int id)
        {
            var plan = await planRepository.GetById(id);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return  View(plan);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var plan = await planRepository.GetById(id);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name, string description, int durationDays, decimal price, bool isActive)
        {
            var plan = await planRepository.GetById(id);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Plan entity has no data annotations, so validate here
            // (limits mirror PlanConfiguration: Name 20, Description 500)
            if(string.IsNullOrWhiteSpace(name) || name.Trim().Length > 20)
            {
                ModelState.AddModelError(nameof(name), "Name is required and must be 20 characters or less.");
            }
            if(string.IsNullOrWhiteSpace(description) || description.Trim().Length > 500)
            {
                ModelState.AddModelError(nameof(description), "Description is required and must be 500 characters or less.");
            }
            if(durationDays <= 0)
            {
                ModelState.AddModelError(nameof(durationDays), "Duration must be at least 1 day.");
            }
            if(price < 0)
            {
                ModelState.AddModelError(nameof(price), "Price cannot be negative.");
            }

            if(!ModelState.IsValid)
            {
                // Show the form again with the submitted values
                plan.Name = name ?? string.Empty;
                plan.Description = description ?? string.Empty;
                plan.DurationDays = durationDays;
                plan.Price = price;
                plan.IsActive = isActive;
                return View(plan);
            }

            plan.Name = name.Trim();
            plan.Description = description.Trim();
            plan.DurationDays = durationDays;
            plan.Price = price;
            plan.IsActive = isActive;
            // UpdatedAt is stamped by AuditSaveChangesInterceptor on SaveChanges.

            planRepository.Update(plan);
            await planRepository.SaveChanges();
            TempData["Toast"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Details), new { id = plan.Id });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var plan = await planRepository.GetById(id);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var plan = await planRepository.GetById(id);
            if(plan == null)
            {
                return RedirectToAction(nameof(Index));
            }

            planRepository.Delete(plan);
            await planRepository.SaveChanges();
            TempData["Toast"] = "Plan deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

    }
}


public interface IServicePay
{
    void Pay();
}

public class InstaPay:IServicePay
{
    public void Pay()
    {
        Console.WriteLine("instaPay");
    }
}

public class OrderService
{
    private readonly IServicePay _servicePay;
    public OrderService(InstaPay servicePay)
    {
        _servicePay = servicePay;
    }
    public void makeOrder()
    {
        _servicePay.Pay();
    }
}
