using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context)
        {
            var passwordHasher = new PasswordHasher<User>();

            // Seed Customer account
            if (!await context.Users.AnyAsync(
                u => u.Email == "customer@andtr.test"))
            {
                var customer = new User
                {
                    FullName = "Demo Customer",
                    Email = "customer@andtr.test",
                    Role = "Customer",
                    Company_Name = "Test Company",
                    Created_At = DateTime.UtcNow,
                    IsActive = true
                };

                customer.Password_Hash =
                    passwordHasher.HashPassword(
                        customer, "Customer@123");

                context.Users.Add(customer);
            }

            // Seed Employee account
            if (!await context.Users.AnyAsync(
                u => u.Email == "employee@andtr.test"))
            {
                var employee = new User
                {
                    FullName = "Demo Employee",
                    Email = "employee@andtr.test",
                    Role = "Employee",
                    Company_Name = "ANDtr",
                    Created_At = DateTime.UtcNow,
                    IsActive = true
                };

                employee.Password_Hash =
                    passwordHasher.HashPassword(
                        employee, "Employee@123");

                context.Users.Add(employee);
            }

            await context.SaveChangesAsync();
        }
    }
}