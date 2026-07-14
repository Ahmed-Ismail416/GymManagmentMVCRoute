using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interface;
using GymManagment.DAL.UnitOfWork.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.UnitOfWork.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repositories = new Dictionary<Type, object>();
        private readonly GymDbContext _gymDbContext;


        public UnitOfWork(GymDbContext gymDbContext, ISessionRepo sessionRepo)
        {
            _gymDbContext = gymDbContext;
            SessionRepo = sessionRepo;
        }

        public ISessionRepo SessionRepo { get; }

        public IGenericRepo<TEntity> Repository<TEntity>() where TEntity : BaseEntity, new()
        { 

            var type = typeof(TEntity);

            // لو الـ Repository موجود بالفعل، رجعها مباشرة
            if (_repositories.TryGetValue(type, out var repository))
            {
                return (IGenericRepo<TEntity>)repository;
            }
            // لو مش موجودة، اعمل واحدة جديدة وخزنها
            var newRepository = new GenericRepo<TEntity>(_gymDbContext);
            _repositories[type] = newRepository;

            return newRepository ;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return await  _gymDbContext.SaveChangesAsync(ct);
        }
    }
}
