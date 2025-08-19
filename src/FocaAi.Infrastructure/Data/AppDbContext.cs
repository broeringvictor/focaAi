using System.Reflection;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Infrastructure.StudyContext.Mappings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<
        ExtendIdentityUser,
        IdentityRole<long>,
        long,
        IdentityUserClaim<long>,
        IdentityUserRole<long>,
        IdentityUserLogin<long>,
        IdentityRoleClaim<long>,
        IdentityUserToken<long>
      >(options)
{
    public DbSet<ExtendIdentityUser> ExtendedIdentityUsers { get; set; }
    public DbSet<FlashCard> FlashCards { get; set; } = null!;
    public DbSet<Question> Questions { get; set; } = null!;
    public DbSet<Exam> Exams { get; set; } = null!;
    public DbSet<Subjects> Subjects { get; set; } = null!;
    public DbSet<UserQuestionProgress> UserQuestionProgresses { get; set; } = null!;
    public DbSet<TopicCluster> TopicClusters { get; set; } = null!;
    public DbSet<LegalCitation> LegalCitations { get; set; } = null!;
    public DbSet<QuestionCitation> QuestionCitations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ensure Identity model (with roles) is configured
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Apply seed data for roles and users
        SeedData.SeedRolesAndUsers(modelBuilder);

        modelBuilder.ApplyConfiguration(new TagMap());
        modelBuilder.ApplyConfiguration(new FlashCardMap());
        modelBuilder.ApplyConfiguration(new QuestionMap());
        modelBuilder.ApplyConfiguration(new ExamMap());
        modelBuilder.ApplyConfiguration(new SubjectsMap());
        modelBuilder.ApplyConfiguration(new UserQuestionProgressMap());
        modelBuilder.ApplyConfiguration(new TopicClusterMap());
        modelBuilder.ApplyConfiguration(new LegalCitationMap());
        modelBuilder.ApplyConfiguration(new QuestionCitationMap());
    }
}