using ElementoDetails.API.Services;
using ElementoDetails.API.Services.Interfaces;
using ElementoDetails.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElementoDetails.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IDatabaseService _databaseService;
        private readonly AuthService _authService;

        public AuthController(IDatabaseService databaseService, AuthService authService)
        {
            _databaseService = databaseService;
            _authService = authService;
        }

        [HttpPost("Login")]
        public string FindUser([FromBody] LoginData loginData)
        {
            string hash = _authService.GenerateHash(loginData.Password);

            int userID = _databaseService.FindUser(loginData.Username, hash);

            if (userID != 0)
            {
                string token = _authService.GenerateToken();
                _databaseService.SaveTokenToDatabase(userID, token);

                return token;
            }
            else
            {
                return null;
            }
        }
    }
}
