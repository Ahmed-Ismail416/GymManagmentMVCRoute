using GymManagment.DAL.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data.Models
{
    public class Trainer  : GymUser
    {
        public Specialty Specialty { get; set; }

        //relations
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
