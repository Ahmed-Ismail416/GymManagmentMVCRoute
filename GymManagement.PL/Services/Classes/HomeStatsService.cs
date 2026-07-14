using GymManagement.PL.Services.Interfaces;
using GymManagement.PL.ViewModels;
using GymManagment.DAL.Data.DbContextGym;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Classes
{
    public class HomeStatsService : IHomeStatsService
    {
        private readonly GymDbContext _context;

        public HomeStatsService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<HomeStatsViewModel> GetHomeStatsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var totalMembers = await _context.members.CountAsync(ct);
            var activeMembers = await _context.memberShips
                .Where(ms => ms.EndDate > now)
                .Select(ms => ms.MemberId)
                .Distinct()
                .CountAsync(ct);
            var trainers = await _context.trainers.CountAsync(ct);
            var upcomingSessions = await _context.sessions.CountAsync(s => s.StartDate > now, ct);
            var ongoingSessions = await _context.sessions.CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct);
            var completedSessions = await _context.sessions.CountAsync(s => s.EndDate < now, ct);

            return new HomeStatsViewModel
            {
                TotalMembers = totalMembers,
                ActiveMembers = activeMembers,
                Trainers = trainers,
                UpcomingSessions = upcomingSessions,
                OngoingSessions = ongoingSessions,
                CompletedSessions = completedSessions
            };
        }
    }
}
