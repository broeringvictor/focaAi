using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Infrastructure.IdentityContext.Mappings;
using FocaAi.Infrastructure.StudyContext.Mappings;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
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
        modelBuilder.ApplyConfiguration(new UserMap());
        modelBuilder.ApplyConfiguration(new RoleMap());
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