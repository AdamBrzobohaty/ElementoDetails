
namespace ElementoDetails.Shared.Models
{
    public class DayWithOrders
    {
        public List<TimeOnly> OpenTimeSlots { get; set; }

        public DayWithOrders(List<TimeOnly> openTimeSlots)
        {
            OpenTimeSlots = openTimeSlots;
        }

        public DayWithOrders()
        {
            OpenTimeSlots = Enumerable.Range(0, 18).Select(x => TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(9 * 60 + x * 30))).ToList();
        }
    }
}
