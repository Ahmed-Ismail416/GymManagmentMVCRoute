using GymManagement.PL.Services.Interfaces;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.UnitOfWork.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.Services.Classes
{
    public class CategoryService : ICategoryService
    { 
        private readonly IUnitOfWork _unitOfWork;
        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Task<IEnumerable<Category>> GetAllCategoriesAsync(bool tracking = false,CancellationToken ct = default)
        {
            var categories = _unitOfWork.Repository<Category>().GetAllAsync(tracking, ct);
            if (categories == null)
            {
                return  Task.FromResult(Enumerable.Empty<Category>());
            }
            return categories;
        }

       
    }
}
