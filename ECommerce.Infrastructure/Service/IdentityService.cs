using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Identity;
using ECommerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Service
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> userManager;

        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }
        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
                return Result<bool>.Fail(Error.NotFount("User Not Found", $"User With Email {email} is Not Found"));
            else
                return Result<bool>.Ok(await userManager.CheckPasswordAsync(user, password));
        }


        public async Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IdentityUserResult>.Fail(Error.NotFount("User Not Found", $"User With Email {email} is Not Found"));
            else
                return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));
        }


        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default)
        {

            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                UserName = registerDto.UserName,
                DisplayName = registerDto.DisplayName
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);

            }
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.DisplayName, user.Email, user.UserName));


        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IReadOnlyList<string>>.Fail(Error.NotFount("User Not Found", $"User With Email {email} is Not Found"));
            var roles = await userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }

        public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            return Result<bool>.Ok(await userManager.FindByEmailAsync(email) is not null);
        }

        public async Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);

            if (user?.Address == null)
                return Result<AddressDto>.Fail(Error.NotFount("User Not Found", $"User With Email {email} is Not Found"));

            var address = user.Address;
            return Result<AddressDto>.Ok(new AddressDto
            {
                City = address.City,
                Country = address.Country,
                FirstName = address.FirstName,
                LastName = address.LastName,
                Street = address.Street,
            });
        }

        public async Task<Result<AddressDto>> UpdateOrInsertUserAddressAsync(string email, AddressDto address)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email);

            if (user?.Address == null)
            {
                user.Address = new Address()
                {
                    City = address.City,
                    Country = address.Country,
                    FirstName = address.FirstName,
                    LastName = address.LastName,
                    Street = address.Street
                };
            }
            else
            {
                user.Address.City = address.City;
                user.Address.Country = address.Country;
                user.Address.FirstName = address.FirstName;
                user.Address.LastName = address.LastName;
                user.Address.Street = address.Street;
            }

            var result = await userManager.UpdateAsync(user);
            if (result.Succeeded)
                return Result<AddressDto>.Ok(address);

            else
                return Result<AddressDto>.Fail(Error.Failure("Update Or Insert Address Fail", string.Join(';', result.Errors.Select(e => e.Description))));

            
        }
    }
}
