using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Classes
{
    public class SessionRepo : GenericRepo<Session>, ISessionRepo
    {
        private readonly GymDbContext _context;
        private readonly DbSet<Session> _dbSet;
        public SessionRepo(GymDbContext context) : base(context)
        {
            _dbSet = context.Set<Session>();
            _context = context;
        }

        public GymDbContext Context { get; }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(CancellationToken ct = default)
        {
            return await  _dbSet.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).ToListAsync(ct);
        }

        public async Task<int> GetSessionBookingsCountAsync(int sessionId )
        {
            return await _context.bookings.AsNoTracking().CountAsync(b => b.SessionId == sessionId);
        }

        public Task<Session> GetSessionWithTrainerAndCategoryAsync(int sessionId, CancellationToken ct = default)
        {
            return _dbSet.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == sessionId, ct);
        }
    }
}
