using Ardalis.GuardClauses;
using FocaAi.Domain.IdentityContext;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace FocaAi.WebApi.Endpoints.Auth
{
    public static class AdminEndpoints
    {
        public static void MapAdminEndpoints(this IEndpointRouteBuilder routes)
        {
            var adminGroup = routes.MapGroup("adminGroup").WithOpenApi();

            /*******************************************************************************************************
            *                           Enforce 2FA for a specific user (called by Admin)                          *
            *******************************************************************************************************/
            adminGroup.MapPost("/Enable2faForUserAsync", async Task<Results<Ok<string>, NotFound<string>>> (string userName, IdentityDbContext dbContext) =>
            {
                Guard.Against.Empty(userName, "Username is missing");

                var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
                if (user == null) return TypedResults.NotFound("User not found");

                user.TwoFactorEnabled = true;
                await dbContext.SaveChangesAsync();

                return TypedResults.Ok("2FA enabled for user");
            })
            .WithName("Enable2faForUser")
            .WithMetadata(new { Summary = "Admin enable 2FA for a user", Description = "Admin can enable 2FA for a user", Tags = new[] { "Admin - API Library" } });

            /******************************************************************************************************
            *                         Revoke 2FA for a specific user (called by Admin)                            *
            *******************************************************************************************************/
            adminGroup.MapPost("/Disable2faForUserAsync", async Task<Results<Ok<string>, NotFound<string>>> (string userName, IdentityDbContext dbContext) =>
            {
                Guard.Against.Empty(userName, "Username is missing");

                var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
                if (user == null) return TypedResults.NotFound("User not found");

                user.TwoFactorEnabled = false;
                await dbContext.SaveChangesAsync();

                return TypedResults.Ok("2FA disabled for user");
            })
            .WithName("Disable2faForUser")
            .WithMetadata(new { Summary = "Admin disable 2FA for a user", Description = "Admin can disable 2FA for a user", Tags = new[] { "Admin - API Library" } });

           /******************************************************************************************************
           *                             Unlock a user's account (called by Admin)                               *
           *******************************************************************************************************/
            adminGroup.MapPost("/UnlockAccountAsync", async Task<Results<Ok<string>, NotFound<string>>> (string userName, IdentityDbContext dbContext) =>
            {
                Guard.Against.Empty(userName, "Username is missing");

                var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
                if (user == null) return TypedResults.NotFound("User not found");

                user.LockoutEnd = null;
                await dbContext.SaveChangesAsync();

                return TypedResults.Ok("Account unlocked");
            })
            .WithName("Unlock Account - Admin")
            .WithMetadata(new { Summary = "Admin unlock a User's account", Description = "A feature where an Admin can unlock a User's account", Tags = new[] { "Admin - API Library" } });

            /******************************************************************************************************
            *                             Lock a user's account (called by Admin)                               *
            *******************************************************************************************************/
            adminGroup.MapPost("/LockAccountAsync", async Task<Results<Ok<string>, NotFound<string>>> (string userName, IdentityDbContext dbContext) =>
            {
                Guard.Against.Empty(userName, "Username is missing");

                var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);
                if (user == null) return TypedResults.NotFound("User not found");

                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100); // Lock indefinitely
                await dbContext.SaveChangesAsync();

                return TypedResults.Ok("Account locked");
            })
            .WithName("Lock Account - Admin")
            .WithMetadata(new { Summary = "Admin lock a user's account", Description = "Admin can lock a user's account", Tags = new[] { "Admin - API Library" } });
        }
    }
}
