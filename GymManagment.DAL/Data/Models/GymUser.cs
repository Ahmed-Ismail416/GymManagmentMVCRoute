using GymManagment.DAL.Data.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data.Models
{
    public abstract class GymUser : BaseEntity
    {

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }

        // Owned value object — flattened into the DB row
        public Address Address { get; set; } = null!;
    }
    
    [Owned]
    public class Address
    {
        public int BuildingNumber { get; set; }

        [Required, MaxLength(30)]
        public string Street { get; set; } = null!;

        [Required, MaxLength(30)]
        public string City { get; set; } = null!;
    }
}
