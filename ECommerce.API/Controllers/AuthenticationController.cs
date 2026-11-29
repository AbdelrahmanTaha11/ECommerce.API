using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            this.authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        =>ToActionResult(await authenticationService.LoginAsync(loginDto));


        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        =>ToActionResult(await authenticationService.RegisterAsync(registerDto));

        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery] string email)
        =>ToActionResult(await authenticationService.CheckEmailExistsAsync(email));

        [Authorize]
        [HttpGet("currentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            
            return ToActionResult(await authenticationService.GetCurrentUserAsync(GetEmailFromToken()));
        }


        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            
            return ToActionResult(await authenticationService.GetUserAddressAsync(GetEmailFromToken()));
        }


        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpdateUserUserAddress(AddressDto address)
        {
            
            return ToActionResult(await authenticationService.UpSertUserAddressAsync(GetEmailFromToken() , address));
        }

        
    }
}
