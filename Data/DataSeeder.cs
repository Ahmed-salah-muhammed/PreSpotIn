using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using preSpotIn.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using preSpotIn.Enums;


namespace preSpotIn.Data
{

    public static class DataSeeder
    {
        public static async Task SeedAllDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            // 1. Seed Roles
            string[] roleNames = { "Admin", "Owner", "Barista", "Client" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Seed B2B Owner User
            var ownerEmail = "owner@workspace.com";
            var businessOwner = await userManager.FindByEmailAsync(ownerEmail);
            if (businessOwner == null)
            {
                businessOwner = new User
                {
                    UserName = AhmedSalah,
                    Email = ownerEmail,
                    FullName = "Ahmed Salah",
                    WalletBalance = 0.00m,
                    CreatedAt = DateTime.Now,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(businessOwner, "Owner@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(businessOwner, "Owner");
                }
            }

            // 3. Seed B2C Client User
            var clientEmail = "client@gmail.com";
            var b2cClient = await userManager.FindByEmailAsync(clientEmail);
            if (b2cClient == null)
            {
                b2cClient = new User
                {
                    UserName = RaafatKamel,
                    Email = clientEmail,
                    FullName = "Raafat Kamel",
                    WalletBalance = 500.00m, // Set initial balance for B2C mock test booking
                    CreatedAt = DateTime.Now,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(b2cClient, "Client@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(b2cClient, "Client");
                }
            }

            // 4. Seed Company (B2B Umbrella)
            if (!context.Companies.Any())
            {
                var testCompany = new Company
                {
                    Name = "Creativo Coworking Space",
                    TaxNumber = "CR-987654321",
                    CreatedAt = DateTime.Now,
                    OwnerId = businessOwner.Id
                };
                context.Companies.Add(testCompany);
                await context.SaveChangesAsync();

                // 5. Seed Workspace (Branch)
                var testWorkspace = new Workspace
                {
                    Name = "Dokki Branch",
                    Description = "12 El-Ansar Street, Dokki, Giza",
                    CompanyId = testCompany.Id
                };
                context.Workspaces.Add(testWorkspace);
                await context.SaveChangesAsync();

                // 6. Seed Resources (Mock items for Canvas/Map rendering UI tests)
                if (!context.Resources.Any())
                {
                    context.Resources.AddRange(
                        new Resource
                        {
                            Name = "Dedicated Desk Chair A1",
                            Type = ResourceType.Chair,
                            PricePerHour = 15.00m,
                            PricePerDay = 100.00m,
                            PricePerMonth = 1500.00m,
                            CoordinateX = 150.5,
                            CoordinateY = 200.0,
                            IsAvailable = true,
                            WorkspaceId = testWorkspace.Id
                        },
                        new Resource
                        {
                            Name = "Hot Desk Chair B5",
                            Type = ResourceType.Chair,
                            PricePerHour = 10.00m,
                            PricePerDay = 70.00m,
                            PricePerMonth = 1000.00m,
                            CoordinateX = 320.0,
                            CoordinateY = 410.5,
                            IsAvailable = true,
                            WorkspaceId = testWorkspace.Id
                        },
                        new Resource
                        {
                            Name = "Premium Meeting Room",
                            Type = ResourceType.MeetingRoom,
                            PricePerHour = 150.00m,
                            PricePerDay = 1000.00m,
                            PricePerMonth = 15000.00m,
                            CoordinateX = 500.0,
                            CoordinateY = 120.0,
                            IsAvailable = true,
                            WorkspaceId = testWorkspace.Id
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }

            // 7. Seed Menu Items (Cafeteria / Value-Added Services marketplace)
            if (!context.MenuItems.Any())
            {
                context.MenuItems.AddRange(
                    new MenuItem { Name = "Espresso", Price = 35.00m, IsAvailable = true },
                    new MenuItem { Name = "Spanish Latte", Price = 55.00m, IsAvailable = true },
                    new MenuItem { Name = "Club Sandwich", Price = 75.00m, IsAvailable = true },
                    new MenuItem { Name = "Laser Printing (A4)", Price = 2.00m, IsAvailable = true }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
