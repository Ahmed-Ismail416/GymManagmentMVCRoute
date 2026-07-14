using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data.Models
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        // 1-25 (DB CHECK constraint)
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        //relations
        public Trainer Trainer { get; set; } = default!;
        public int TrainerId { get; set; }

        public Category Category { get; set; } = default!;
        public int CategoryId { get; set; }

        public ICollection<Booking> SessionsMemebers { get; set; } = default!;
    }
}
