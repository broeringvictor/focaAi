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
        // Garante que o modelo do Identity seja configurado primeiro
        base.OnModelCreating(modelBuilder);

        // Aplica TODAS as suas configurações de mapeamento (TagMap, QuestionMap, IdentityUserMap, etc.)
        // de uma só vez, de forma automática.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Aplica os dados iniciais (seed) após o modelo estar totalmente configurado.
        SeedData.SeedRolesAndUsers(modelBuilder);
    }
}