using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Entities.Enums;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DAL.Data.SeedData
{
    public static class UserDataSeeding
    {
        public static async Task<bool> SeedData(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            try
            {
                bool hasRoles = roleManager.Roles.Any();
                bool hasUsers = userManager.Users.Any();

                if (hasUsers && hasRoles)
                    return false;

                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>()
                    {
                        new IdentityRole(){Name = Role.SuperAdmin.ToString()},
                        new IdentityRole(){Name = Role.Admin.ToString()}
                    };

                    foreach (var role in roles)
                    {
                        var roleExists = await roleManager.RoleExistsAsync(role.Name!);
                        if (!roleExists)
                            await roleManager.CreateAsync(role);
                    }
                }
                if (!hasUsers)
                {
                    var supperAdminUser = new ApplicationUser()
                    {
                        FirstName = "Abdelrahman",
                        LastName = "Zagloul",
                        UserName = "AbdelrahmanZagloul",
                        Email = "abdelrahman.zagloul.dev@gmail.com",
                        PhoneNumber = "01285168885"
                    };
                    var adminUser = new ApplicationUser()
                    {
                        FirstName = "TestAdmin",
                        LastName = "test",
                        UserName = "TestAdmin",
                        Email = "test.admin@gmail.com",
                        PhoneNumber = "01212154823"
                    };

                    await userManager.CreateAsync(supperAdminUser, "Abdo12345");
                    await userManager.AddToRoleAsync(supperAdminUser, Role.SuperAdmin.ToString());
                    await userManager.CreateAsync(adminUser, "Admin12345");
                    await userManager.AddToRoleAsync(adminUser, Role.Admin.ToString());
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
