using ElementoDetails.Shared.Models;

namespace ElementoDetails.API.Services.Interfaces
{
    public interface IDatabaseService 
    {
        public void Open();                       
        public List<Order> GetOrders();
        public void AddNewOrder(Order order);
        public DayWithOrders GetDateWithOrders(DateTime selectedDate);
        public DateTime? FindToken(string token);
        public int FindUser(string userName, string hash);
        public void SaveTokenToDatabase(int userid, string token);
        public void CleanOldTokens();
    }
}
