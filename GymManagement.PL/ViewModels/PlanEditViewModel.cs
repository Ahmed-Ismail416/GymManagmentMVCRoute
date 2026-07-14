using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.ViewModels
{
    public class PlanEditViewModel
    {
        
        public string Name { get; set; } = string.Empty;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int DurationDays { get; set; } // in days
        [Required]
        public string Description { get; set; } = string.Empty;
    }
}
