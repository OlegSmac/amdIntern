using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Vehicles.Application.Abstractions;
using Vehicles.Domain.Users.Models;

namespace Vehicles.Infrastructure.Data;

/// <summary>
/// Seeds base data required for the application (e.g. default admin).
/// Categories are seeded via EF Core HasData in VehiclesDbContext.
/// </summary>
public static class DataSeeder
{
    public const string SeedAdminUserName = "OlegSmac";
    public const string SeedAdminEmail = "olegsmac@email.com";
    public const string SeedAdminFirstName = "admin";
    public const string SeedAdminLastName = "admin";
    public const string AdminRoleName = "Admin";

    /// <summary>
    /// Default password for the seeded admin (pet project).
    /// Override with ADMIN_SEED_PASSWORD environment variable if needed.
    /// </summary>
    private const string DefaultAdminPassword = "password";

    /// <summary>
    /// Ensures the Admin role exists and creates the default admin user and Admins row if they do not exist.
    /// </summary>
    public static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IUnitOfWork unitOfWork,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        // Ensure Admin role exists
        if (!await roleManager.RoleExistsAsync(AdminRoleName))
        {
            await roleManager.CreateAsync(new IdentityRole(AdminRoleName));
            logger.LogInformation("Created role: {Role}", AdminRoleName);
        }

        var existingUser = await userManager.FindByNameAsync(SeedAdminUserName);
        if (existingUser != null)
        {
            // Ensure Admins row exists for this user (e.g. if user was created manually)
            var existingAdmin = await unitOfWork.AdminRepository.GetByIdAsync(existingUser.Id);
            if (existingAdmin == null)
            {
                await unitOfWork.ExecuteTransactionAsync(async () =>
                {
                    await unitOfWork.AdminRepository.CreateAsync(new Admin
                    {
                        Id = existingUser.Id,
                        FirstName = SeedAdminFirstName,
                        LastName = SeedAdminLastName
                    });
                    await unitOfWork.SaveAsync();
                });
                logger.LogInformation("Created Admins row for existing user {UserName}", SeedAdminUserName);
            }
            return;
        }

        var password = Environment.GetEnvironmentVariable("ADMIN_SEED_PASSWORD") ?? DefaultAdminPassword;
        var user = new ApplicationUser
        {
            UserName = SeedAdminUserName,
            Email = SeedAdminEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            logger.LogError("Failed to create seed admin user: {Errors}",
                string.Join("; ", createResult.Errors.Select(e => e.Description)));
            throw new InvalidOperationException(
                $"Could not create seed admin: {string.Join("; ", createResult.Errors.Select(e => e.Description))}");
        }

        await userManager.AddToRoleAsync(user, AdminRoleName);

        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await unitOfWork.AdminRepository.CreateAsync(new Admin
            {
                Id = user.Id,
                FirstName = SeedAdminFirstName,
                LastName = SeedAdminLastName
            });
            await unitOfWork.SaveAsync();
        });

        logger.LogInformation("Seeded default admin user: {UserName} (Id: {UserId})", SeedAdminUserName, user.Id);
    }
}
