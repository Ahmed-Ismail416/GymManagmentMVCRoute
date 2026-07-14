using GymManagment.DAL.Data.Models;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Interface
{
    public  interface IGenericRepo<TEntity> where TEntity : BaseEntity, new()
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken ct = default);
        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        //any async
        public Task<bool> AnyAsync(Expression<Func<TEntity,bool>> predicate, CancellationToken ct);
        public void AddAsync(TEntity entity);
        public void UpdateAsync(TEntity entity);
        public void DeleteAsync(TEntity entity);

        public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity,bool>> predicate, bool tracking = false, CancellationToken ct = default);
    }
}
