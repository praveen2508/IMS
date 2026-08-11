using IMS.Common;
using IMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Infrastructure
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if(!await context.Roles.AnyAsync())
            {
                context.Roles.AddRange( new Role
                {
                    Id = 1,
                    Name = "Admin",
                    CreatedAt = CommonHelper.GenerateDateTime(),
                    Description = "Role have all access",
                    IsActive = true,
                    UpdatedAt = CommonHelper.GenerateDateTime()
                },
                new Role
                {
                    Id = 2,
                    Name = "Manager",
                    CreatedAt = CommonHelper.GenerateDateTime(),
                    Description = "Role have partially access",
                    IsActive = true,
                    UpdatedAt = CommonHelper.GenerateDateTime(),
                },
                new Role
                {
                    Id = 3,
                    Name = "Employee",
                    CreatedAt = CommonHelper.GenerateDateTime(),
                    Description = "Role have limited access",
                    IsActive = true,
                    UpdatedAt = CommonHelper.GenerateDateTime(),
                }
                );
                await context.SaveChangesAsync();
            }
            if (!await context.Users.AnyAsync(u=>u.Email == "admin@company.com"))
            {
                var admin = new User
                {
                    Id = CommonHelper.GenerateId(),
                    Email = "admin@company.com",
                    UserName = "admin",
                    FirstName = "Praveen",
                    LastName = "Singh",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    IsEmailVerified = true,
                    IsPhoneVerified = true,
                    LastLoginAt = CommonHelper.GenerateDateTime(),
                    PhoneNumber = "+01-29332933",
                    UpdatedAt = CommonHelper.GenerateDateTime(),
                    IsActive = true,
                    CreatedOn = CommonHelper.GenerateDateTime(),
                };
                context.Users.Add(admin);
                await context.SaveChangesAsync();

                context.UserRoles.Add(new UserRole
                {
                    UserId = admin.Id,
                    RoleId = 1
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
