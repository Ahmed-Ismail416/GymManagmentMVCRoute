using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.ViewModels
{
    public class PlanViewModel
    {
        //id,name,price,duration,description,isActive 
        public int  Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; } // in days
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }


    }
}
