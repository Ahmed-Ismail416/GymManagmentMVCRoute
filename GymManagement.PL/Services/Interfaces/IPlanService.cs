using GymManagement.PL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel?>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default);
        public Task<PlanDetailsViewModel?> GetPlanDetailsAsync(int id, CancellationToken ct);
        public Task<PlanEditViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct);
        //update
        public Task<int> UpdatePlanAsync(int id, PlanEditViewModel model, CancellationToken ct);
        //activate 
        public Task<int> ActivatePlanAsync(int id, CancellationToken ct);

    }
}
