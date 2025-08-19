using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;

namespace FocaAi.Infrastructure.Data
{
    public static class SeedData
    {
        public static void SeedRolesAndUsers(ModelBuilder builder)
        {
            // Seed roles
            builder.Entity<IdentityRole<long>>().HasData(
                new IdentityRole<long> { Id = 1, Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole<long> { Id = 2, Name = "User", NormalizedName = "USER" },
                new IdentityRole<long> { Id = 3, Name = "Qa", NormalizedName = "QA" }
            );

            // Seed users
            builder.Entity<ExtendIdentityUser>().HasData(
                new ExtendIdentityUser
                {
                    Id = 1,
                    UserName = "string4",
                    NormalizedUserName = "STRING4",
                    Email = "user@example.com",
                    NormalizedEmail = "USER@EXAMPLE.COM",
                    EmailConfirmed = false,
                    PasswordHash = "AQAAAAIAAYagAAAAELNSkTanLtE35z4s/YMe2pks+t6xCd7UZfZyduBMcuxJPopgdEcYmQdUhhPr/PDotg==",
                    SecurityStamp = "M646EOPZA5FUTBWNHGGQSH7C7K7GPTY6",
                    ConcurrencyStamp = "68f8a171-8d55-4196-8bff-8dbb76237385",
                    PhoneNumber = null,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnd = null,
                    LockoutEnabled = true,
                    AccessFailedCount = 0,
                    FullName = "Jane Bloggs",
                    PictureUrl = null,
                    RefreshToken = null,
                    RefreshTokenExpiry = null
                },
                new ExtendIdentityUser
                {
                    Id = 2,
                    UserName = "string13456",
                    NormalizedUserName = "STRING13456",
                    Email = "user@example6.com",
                    NormalizedEmail = "USER@EXAMPLE6.COM",
                    EmailConfirmed = false,
                    PasswordHash = "AQAAAAIAAYagAAAAEFr0LgSGpJNLW6YLQN9Z7sjtmW3LEIjO5wIxGul5maQd3A4zD9CqOAqsBbiQ8m4Xag==",
                    SecurityStamp = "G2UNOKQAHAAQL33PYMQ7IAC724OPCY3G",
                    ConcurrencyStamp = "c772f240-6771-4ef5-b7a8-6c316ab651ad",
                    PhoneNumber = null,
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    LockoutEnd = null,
                    LockoutEnabled = true,
                    AccessFailedCount = 0,
                    FullName = "Joe Bloggs",
                    PictureUrl = null,
                    RefreshToken = null,
                    RefreshTokenExpiry = null
                }
            );
        }
    }
}
