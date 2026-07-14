using GymManagment.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Interface
{
    public interface ISessionRepo : IGenericRepo<Session>
    {
        public Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(  CancellationToken ct = default);
        public Task<Session> GetSessionWithTrainerAndCategoryAsync(int sessionId, CancellationToken ct = default);
        public Task<int> GetSessionBookingsCountAsync(int sessionId);
    }
}
