using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using GymManagment.DAL.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Repositories.Classes
{
    public class PlanRepo :  GenericRepo<Plan> , IPlanRepo
    {
        public PlanRepo(GymDbContext context) : base(context)
        {
            
        }

    }
}
