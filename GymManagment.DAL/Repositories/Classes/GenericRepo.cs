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
    public class GenericRepo<TEntity> : IGenericRepo<TEntity> where TEntity : BaseEntity, new()
    {
        public GymDbContext _context { get; }
        private readonly DbSet<TEntity> _set;
        public GenericRepo(GymDbContext context)
        {
            _context = context;
            _set = _context.Set<TEntity>();
        }


        public  void AddAsync(TEntity entity)
        {
            _set.Add(entity);
        
        }

        public void DeleteAsync(TEntity entity)
        {
            _set.Remove(entity);
          
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking, CancellationToken ct)
        {
           IQueryable<TEntity> query = tracking == true ? _set : _set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _set.FindAsync(id, ct);
        }

        public void UpdateAsync(TEntity entity)
        {
            _set.Update(entity);
            
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity,bool>> predicate, CancellationToken ct)
        {
            return await _set.AnyAsync(predicate,ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            var query = tracking == true ? _set : _set.AsNoTracking();  
            return await query.FirstOrDefaultAsync(predicate, ct);
        }
    }
}
