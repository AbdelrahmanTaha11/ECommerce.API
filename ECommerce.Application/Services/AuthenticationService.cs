using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService identityService;

        public AuthenticationService(IIdentityService identityService)
        {
            this.identityService = identityService;
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            //Get User By Email
            var userResult = await identityService.FindUserByEmailAsync(loginDto.Email);
            if (!userResult.IsSuccess) return Result<UserDto>.Fail(userResult.Errors);

            //Check Password    
            var passwordResult = await identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if(!passwordResult.IsSuccess) return Result<UserDto>.Fail(passwordResult.Errors);
            if(!passwordResult.data) return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email or Password"));


            return Result<UserDto>.Ok(new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = "Token"
            });

        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto RegisterDto, CancellationToken ct = default)
        {
            var userResult = await identityService.CreateUserAsync(RegisterDto);
            if (!userResult.IsSuccess) return Result<UserDto>.Fail(userResult.Errors);


            var user = userResult.data;
            return Result<UserDto>.Ok(new UserDto
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = "Token"

            });
        }
    }
}
