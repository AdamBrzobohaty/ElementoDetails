using Microsoft.AspNetCore.Mvc;
using ElementoDetails.Shared.Models;
using ElementoDetails.API.Services.Interfaces;

namespace ElementoDetails.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class OrderController : ControllerBase
    {
        private readonly IDatabaseService _databaseService;

        public OrderController(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [HttpGet("GetOrders")]
        public List<Order> GetOrders(string token)  
        {
            if (token != null && (DateTime)_databaseService.FindToken(token) > DateTime.UtcNow.AddHours(2))
            {
                return _databaseService.GetOrders();
            }
            else
            {
                return null;
            }
        }

        [HttpPost("AddNewOrder")]
        public void AddNewOrder(Order order)
        {
            _databaseService.AddNewOrder(order);
        }

        [HttpGet("GetDateWithOrders")]
        public DayWithOrders GetDateWithOrders(DateTime selectedDate)
        {
            return _databaseService.GetDateWithOrders(selectedDate);
        }
    }
}
