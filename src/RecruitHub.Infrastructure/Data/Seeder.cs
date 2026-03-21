using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using RecruitHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RecruitHub.Infrastructure.Data
{
    public static class Seeder

    {

        public static async Task SeedRoleAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            string[] roles = { "Admin", "Employer", "Applicant" };

            foreach(var roleName in roles)
            {
                if(!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }



            var adminEmail = "admin@admin.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true 
                };

                
                var result = await userManager.CreateAsync(newAdmin, "Admin@123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}
