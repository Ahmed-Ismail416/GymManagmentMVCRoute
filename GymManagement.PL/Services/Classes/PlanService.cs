using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Interface;
using GymManagment.DAL.UnitOfWork.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Classes
{
    public class PlanService : IPlanService
    {
        public IUnitOfWork _unitOfWork { get; }

        public PlanService(IUnitOfWork unitOfwork)
        {
            _unitOfWork = unitOfwork;
        }
        public async Task<IEnumerable<PlanViewModel?>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default)
        {
            var plans = await _unitOfWork.Repository<Plan>().GetAllAsync(tracking, ct);
            if(plans == null)
            {
                return null;
            }
            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });
        }

        public async Task<PlanDetailsViewModel?> GetPlanDetailsAsync(int id, CancellationToken ct)
        {
            var plan =await  _unitOfWork.Repository<Plan>().GetByIdAsync(id, ct);
            if(plan == null)
            {
                return null;
            }
            return new PlanDetailsViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                IsActive = plan.IsActive
            };
        }

        public async Task<int> UpdatePlanAsync(int id, PlanEditViewModel model, CancellationToken ct)
        {
            var plan = await _unitOfWork.Repository<Plan>().GetByIdAsync(id, ct);
            if(plan == null)
            {
                return 0;
            }
        
            plan.Name = model.Name;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            _unitOfWork.Repository<Plan>().UpdateAsync(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result; // Update successful
        }

        public async Task<PlanEditViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.Repository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
            {
                return null;
            }
            return new PlanEditViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };
        }

        public async Task<int> ActivatePlanAsync(int id, CancellationToken ct)
        {
            var plan = await _unitOfWork.Repository<Plan>().GetByIdAsync(id, ct);
            if (plan == null)
            {
                return 0;
            }
            plan.IsActive = !plan.IsActive; // Toggle the IsActive status
            _unitOfWork.Repository<Plan>().UpdateAsync(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result; // Update successful
        }
    }
}
