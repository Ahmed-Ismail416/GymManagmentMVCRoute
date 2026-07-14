using GymManagment.DAL.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.PL.ViewModels
{
    public class MemberViewModels
    {
        //photo, name, email ,gender, phone, action
        public int Id { get; set; }
        public string? photo { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Gender { get; set; } 
        public string Phone { get; set; }

        // memeber Details
        public string? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? PlanName { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }


    }
}
