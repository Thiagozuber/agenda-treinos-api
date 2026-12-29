using AgendaTreinos.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace AgendaTreinos.Api.Data;

public class AgendaTreinosDbContext : DbContext
{
    public AgendaTreinosDbContext(DbContextOptions<AgendaTreinosDbContext> options) : base(options) { }

    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Exercicio> Exercicios => Set<Exercicio>();
    public DbSet<Treino> Treinos => Set<Treino>();
    public DbSet<TreinoExercicio> TreinoExercicios => Set<TreinoExercicio>();
    public DbSet<CheckIn> CheckIns => Set<CheckIn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>().HasIndex(a => a.Email).IsUnique();
        modelBuilder.Entity<Aluno>().Property(a => a.Nome).HasMaxLength(120);
        modelBuilder.Entity<Exercicio>().Property(e => e.Nome).HasMaxLength(120);
        modelBuilder.Entity<TreinoExercicio>()
            .HasIndex(te => new { te.TreinoId, te.ExercicioId }).IsUnique();
        modelBuilder.Entity<CheckIn>()
            .HasOne(c => c.Treino).WithMany()
            .HasForeignKey(c => c.TreinoId).OnDelete(DeleteBehavior.SetNull);
    }
}
