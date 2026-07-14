using GymManagement.PL.ViewModels;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Interfaces
{
    public interface IHomeStatsService
    {
        Task<HomeStatsViewModel> GetHomeStatsAsync(CancellationToken ct = default);
    }
}
