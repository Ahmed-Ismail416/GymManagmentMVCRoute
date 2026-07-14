using GymManagement.PL.Cmmon;
using GymManagement.PL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Interfaces
{
    public interface ISessionService
    {

        public Task<Result<SessionDetailsViewModel?>> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        public Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default);

        public Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

        public Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default);
        public Task<IEnumerable<TrainerSelectViewModel>> GetTrainerForDropDownAsync(CancellationToken ct = default);

        public Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int id, CancellationToken ct = default);
        public Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        public Task<Result> DeleteSessionAsync(int id, CancellationToken ct = default);

    }
}
