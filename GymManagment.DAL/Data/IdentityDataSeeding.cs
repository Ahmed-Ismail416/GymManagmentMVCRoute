using GymManagment.DAL.Data.DbContextGym;
using GymManagment.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data
{
    public static  class IdentityDataSeeding
    {
        public static async Task IdentitySeddingAsync(RoleManager<IdentityRole> _roleManager, UserManager<ApplicationUser> _userManager,ILogger logger)
        {
            bool hasUsers = await _userManager.Users.AnyAsync();
            bool hasRoles = await _roleManager.Roles.AnyAsync();
            if (hasUsers && hasRoles) return;
            //check roles
            try
            {

                if (!hasRoles)
                {
                    var Roles = new List<IdentityRole>
                    {
                        new IdentityRole { Name = "SuperAdmin", NormalizedName = "SUPERADMIN" },
                        new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },

                    };

                    foreach (var role in Roles)
                    {
                        if (!await _roleManager.RoleExistsAsync(role.Name))
                        {
                            var result = await _roleManager.CreateAsync(role);
                            if(!result.Succeeded)
                            {
                                logger.LogError("Failed to create role: {RoleName}. Errors: {Errors}", role.Name, string.Join(", ", result.Errors.Select(e => e.Description)));
                            }
                        }
                  
                    }
                }
                //check admins 
                if (!hasUsers)
            {
                var SuperAdmin = new ApplicationUser
                {
                    FirstName = "Super",
                    LastName = "Admin",
                    UserName="SuperAdmin",
                    Email = "superadmin@gmail.com"
                };
                var Admin = new ApplicationUser
                {
                    FirstName = "Admin",
                    LastName = "Admin",
                    UserName="Admin",
                    Email = "admin@gmail.com"
                };
                var result = await _userManager.CreateAsync(SuperAdmin, "Admin@123");
                if (!result.Succeeded)
                {
                    logger.LogError("Failed to create SuperAdmin user. Errors: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                await _userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");

                result = await _userManager.CreateAsync(Admin, "Admin@123");
                if (!result.Succeeded)
                {
                    logger.LogError("Failed to create Admin user. Errors: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                }
                await _userManager.AddToRoleAsync(Admin, "Admin");

            }
                return;
            }catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while checking for existing roles and users.");
                return;
            }
        }
    }
}
