using GymManagement.PL.ViewModels;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Interfaces
{
    public interface ITrainerService
    {
        public Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(bool tracking = false, CancellationToken ct = default);
        public Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct);
        public Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct);
        public Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct);
        public Task<int> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct);
        public Task<int> DeleteTrainerAsync(int id, CancellationToken ct);
        public Task<bool> IsEmailUniqueAsync(string email, int? excludeId, CancellationToken ct);
        public Task<bool> IsPhoneUniqueAsync(string phone, int? excludeId, CancellationToken ct);
        public Task<bool> HasActiveSessionsAsync(int id, CancellationToken ct);

    }
}
