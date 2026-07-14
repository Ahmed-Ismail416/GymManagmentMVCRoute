using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Interface;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.UnitOfWork.Interfaces
{
    public interface IUnitOfWork
    {
        public IGenericRepo<TEntity> Repository<TEntity>() where TEntity : BaseEntity, new();
        public Task<int> SaveChangesAsync(CancellationToken ct = default);

        public ISessionRepo SessionRepo { get; }
    }
}
