using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.Data;

public static class SeedData
{
    public static void SeedCoreData(ModelBuilder builder)
    {
        // Roles
    builder.Entity<IdentityRole<Guid>>().HasData(
        new IdentityRole<Guid>
        {
            Id = new Guid("00000000-0000-0000-0000-000000000001"),
            Name = "Admin",
            NormalizedName = "ADMIN",
            ConcurrencyStamp = "11111111-1111-1111-1111-111111111111"
        },
        new IdentityRole<Guid>
        {
            Id = new Guid("00000000-0000-0000-0000-000000000002"),
            Name = "User",
            NormalizedName = "USER",
            ConcurrencyStamp = "22222222-2222-2222-2222-222222222222"
        },
        new IdentityRole<Guid>
        {
            Id = new Guid("00000000-0000-0000-0000-000000000003"),
            Name = "Qa",
            NormalizedName = "QA",
            ConcurrencyStamp = "33333333-3333-3333-3333-333333333333"
        }
    );
        // Users
        builder.Entity<ExtendIdentityUser>().HasData(
            new ExtendIdentityUser
            {
                Id = new Guid("00000000-0000-0000-0000-000000000001"),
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
                Id = new Guid("00000000-0000-0000-0000-000000000002"),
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

        // Subjects (enum LawSubject -> seed)
        var subjectSeeds = Enum.GetValues(typeof(LawSubject))
            .Cast<LawSubject>()
            .Select(e => new Subjects(e))
            .ToArray();
        builder.Entity<Subjects>().HasData(subjectSeeds);
    }
}