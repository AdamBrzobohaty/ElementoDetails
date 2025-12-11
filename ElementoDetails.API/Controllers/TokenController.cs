using ElementoDetails.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElementoDetails.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TokenController : ControllerBase
    {
        private readonly IDatabaseService _databaseService;

        public TokenController(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [HttpPost("ClearOldTokens")]
        public void CleanOldTokens()
        {
            _databaseService.CleanOldTokens();
        }
    }
}