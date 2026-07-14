namespace GymManagment.BLL.Views
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }

        // Category Info
        public string CategoryName { get; set; } = string.Empty;

        // Status & Display
        public string Status { get; set; } = "Upcoming"; // Upcoming, Ongoing, Completed
        public string Description { get; set; } = string.Empty;

        // Trainer Info
        public string TrainerName { get; set; } = string.Empty;

        // Capacity
        public int Capacity { get; set; }
        public int BookedSlots { get; set; }

        // Time
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Computed Field: Duration
        public string Duration
        {
            get
            {
                var duration = EndDate - StartDate;
                return $"{(int)duration.TotalHours} Hours {duration.Minutes} Minutes";
            }
        }
    }
}

 
