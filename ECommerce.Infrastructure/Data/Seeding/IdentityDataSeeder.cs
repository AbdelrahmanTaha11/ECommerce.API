using ECommerce.Domain.Contracts;
using ECommerce.Infrastructure.Identity.Data;
using ECommerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Data.Seeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<IdentityDataSeeder> logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext , UserManager<ApplicationUser> userManager 
                                    , RoleManager<IdentityRole>roleManager , ILogger<IdentityDataSeeder> logger)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.logger = logger;
        }

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {

                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct);

                if (!await roleManager.Roles.AnyAsync(ct))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));

                }

                if (!await userManager.Users.AnyAsync(ct))
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = " Abdo Taha",
                        Email = "Abdo@gmail.com",
                        UserName = "AbdoTaha",
                        PhoneNumber = "01124532847"
                    };
                    var createResult = await userManager.CreateAsync(admin, "P@ssw0rd!");
                    if (createResult.Succeeded)
                       await userManager.AddToRoleAsync(admin, "SuperAdmin");
                    else
                    {
                        var error = string.Join(';', createResult.Errors.Select(e => e.Description));
                        logger.LogWarning($"Cannot Seed Default Admin {error}");
                    }

                }

            }
            catch (Exception ex)
            {

                logger.LogError( ex, $"Identity Data Seeding Faild");
                return;
            }
            
        }
    }
}
