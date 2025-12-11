using ElementoDetails.Shared.Enums;

namespace ElementoDetails.Shared.Models
{
    public class Order
    {
        public DateTime? Date { get; set; }
        public int? ID { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public Programs SelectedProgram { get; set; }
        public DateTime? ReservationTime { get; set; }
        public Status Status { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public Order(
            DateTime? date,
            int? id,
            string name,
            string surname,
            Programs selectedProgram,
            DateTime? reservationTime,
            Status status,
            string phoneNumber,
            string email)
        {
            Date = date;
            ID = id;
            Name = name;
            Surname = surname;
            SelectedProgram = selectedProgram;
            ReservationTime = reservationTime;
            Status = status;
            PhoneNumber = phoneNumber;
            Email = email;
        }
    }
}
