using ElementoDetails.Shared.Enums;

namespace ElementoDetails.Shared.Models
{
    public class OrderInProgress
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime ReservationDay { get; set; }
        public TimeOnly ReservationTime { get; set; }
        public Programs? SelectedProgram { get; set; }
    }
}
