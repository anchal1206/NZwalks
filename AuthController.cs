using Microsoft.AspNetCore.Mvc;
using NZWalksApi.Repositories;

namespace NZWalksApi.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class AuthController : Controller
    {
        private readonly IUserRepository userRepository;
        private readonly ITokenHandler tokenHandler;

        public AuthController(IUserRepository userRepository,JwtTokenHandler tokenHandler)
        {
            this.userRepository = userRepository;
            this.tokenHandler = tokenHandler;
        }

        [HttpPost]
        [Route("login")]
        public async Task< IActionResult> LoginAsync(Models.DTOs.LoginRequest loginRequest)
        {

            // validate the incoming request check user name not null or empty 
            // fuiernt validation is applied login request dto is created 
            // iterator will automaticlly check the request paramaters are not empty 
            // check if the user is authentication
            // check username and password

         var user =  await userRepository.AuthenticateAsync(loginRequest.UserName, loginRequest.Password);
            if (user!=null) 
            {
                // the generate the jwt token and return
               var token =  await tokenHandler.CreateTokenAsync(user);
                return Ok(token);
            }
            // return bad request
            return BadRequest();
        }
    }
}
