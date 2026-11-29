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
        private readonly ITokenService tokenService;

        public AuthenticationService(IIdentityService identityService , ITokenService tokenService)
        {
            this.identityService = identityService;
            this.tokenService = tokenService;
        }

        public Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
        {
            return identityService.EmailExistsAsync(email, ct);
        }

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email)
        {
            var userResult = await identityService.FindUserByEmailAsync(email);
            var user = userResult.data;
            var roles = await identityService.GetUserRolesAsync(userResult.data.Email);
            var token = tokenService.CreateToken(user.Id, user.Email, user.UserName,roles.data);
            return Result<UserDto>.Ok(new UserDto
            {
               
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = token
            });
        }

        public async Task<Result<AddressDto>> GetUserAddressAsync(string email)
        {
            return await identityService.GetUserAddressByEmailAsync(email);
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

            var roleResult = await identityService.GetUserRolesAsync(userResult.data.Email);
            var token = tokenService.CreateToken(userResult.data.Id, userResult.data.Email, userResult.data.DisplayName, roleResult.data);
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token
            });

        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto RegisterDto, CancellationToken ct = default)
        {
            var userResult = await identityService.CreateUserAsync(RegisterDto);
            if (!userResult.IsSuccess) return Result<UserDto>.Fail(userResult.Errors);


            var roleResult = await identityService.GetUserRolesAsync(userResult.data.Email);
            var token = tokenService.CreateToken(userResult.data.Id, userResult.data.Email, userResult.data.DisplayName, roleResult.data);
            var user = userResult.data;
            return Result<UserDto>.Ok(new UserDto
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = token

            });
        }

        public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto address)
        {
            return await identityService.UpdateOrInsertUserAddressAsync(email , address);
        }
    }
}
