using System.Reflection;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Entities.Questions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<
        ExtendIdentityUser,
        IdentityRole<Guid>,
        Guid,
        IdentityUserClaim<Guid>,
        IdentityUserRole<Guid>,
        IdentityUserLogin<Guid>,
        IdentityRoleClaim<Guid>,
        IdentityUserToken<Guid>
    >(options)
{
    public DbSet<Flashcard> FlashCards { get; set; } = null!;
    public DbSet<Question> Questions { get; set; } = null!;
    public DbSet<Exam> Exams { get; set; } = null!;
    public DbSet<UserQuestionProgress> UserQuestionProgresses { get; set; } = null!;
    public DbSet<UserFlashCardProgress> UserFlashCardProgresses { get; set; } = null!;
    
    // Payment
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<Voucher> Vouchers { get; set; } = null!;

    // Products
    public DbSet<FocaAi.Domain.ProductContext.Entities.Product> Products { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Garante que o modelo do Identity seja configurado primeiro
        base.OnModelCreating(modelBuilder);

        // Aplica TODAS as suas configurações de mapeamento de uma só vez, de forma automática.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Aplica os dados iniciais (seed) após o modelo estar totalmente configurado.
        SeedData.SeedCoreData(modelBuilder);
    }
}