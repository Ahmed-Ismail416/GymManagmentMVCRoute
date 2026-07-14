namespace GymManagment.DAL.Data.Models
{
    public class Plan : BaseEntity
    {
 
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }   // soft-delete flag

        //relations 
        public ICollection<MemberShip> PlanMembers { get; set; } = default!;

    }
}
