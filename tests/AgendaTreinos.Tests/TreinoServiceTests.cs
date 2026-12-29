using AgendaTreinos.Api.Data;
using AgendaTreinos.Api.Domain;
using AgendaTreinos.Api.Dtos;
using AgendaTreinos.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AgendaTreinos.Tests;

public class TreinoServiceTests
{
    private static AgendaTreinosDbContext NovoContexto()
    {
        var options = new DbContextOptionsBuilder<AgendaTreinosDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AgendaTreinosDbContext(options);
        db.Alunos.Add(new Aluno { Id = 1, Nome = "Aluno Exemplo", Email = "aluno@exemplo.com" });
        db.Exercicios.AddRange(
            new Exercicio { Id = 1, Nome = "Supino reto", GrupoMuscular = "Peito" },
            new Exercicio { Id = 2, Nome = "Supino inclinado", GrupoMuscular = "Peito" },
            new Exercicio { Id = 3, Nome = "Agachamento", GrupoMuscular = "Pernas" });
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task CriarTreino_ComExerciciosValidos_SalvaNaOrdem()
    {
        using var db = NovoContexto();
        var service = new TreinoService(db);

        var treino = await service.CriarTreinoAsync(new TreinoRequest(1, "Treino A", new List<TreinoExercicioRequest>
        {
            new(1, 4, 10),
            new(3, 3, 12)
        }));

        Assert.Equal(2, treino.Exercicios.Count);
        Assert.Equal(1, treino.Exercicios[0].Ordem);
        Assert.Equal(2, treino.Exercicios[1].Ordem);
    }

    [Fact]
    public async Task CriarTreino_AlunoInexistente_LancaRegraNegocio()
    {
        using var db = NovoContexto();
        var service = new TreinoService(db);

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            service.CriarTreinoAsync(new TreinoRequest(99, "Treino X",
                new List<TreinoExercicioRequest> { new(1, 4, 10) })));
    }

    [Fact]
    public async Task TrocarExercicio_MesmoGrupoMuscular_Funciona()
    {
        using var db = NovoContexto();
        var service = new TreinoService(db);
        var treino = await service.CriarTreinoAsync(new TreinoRequest(1, "Treino A",
            new List<TreinoExercicioRequest> { new(1, 4, 10) }));

        var item = await service.TrocarExercicioAsync(treino.Id, 1, 2);

        Assert.Equal(2, item.ExercicioId);
    }

    [Fact]
    public async Task TrocarExercicio_GrupoMuscularDiferente_LancaRegraNegocio()
    {
        using var db = NovoContexto();
        var service = new TreinoService(db);
        var treino = await service.CriarTreinoAsync(new TreinoRequest(1, "Treino A",
            new List<TreinoExercicioRequest> { new(1, 4, 10) }));

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            service.TrocarExercicioAsync(treino.Id, 1, 3));
    }

    [Fact]
    public async Task RegistrarCheckIn_TreinoDeOutroAluno_LancaRegraNegocio()
    {
        using var db = NovoContexto();
        db.Alunos.Add(new Aluno { Id = 2, Nome = "Outra Pessoa", Email = "outra@exemplo.com" });
        db.SaveChanges();
        var service = new TreinoService(db);
        var treino = await service.CriarTreinoAsync(new TreinoRequest(1, "Treino A",
            new List<TreinoExercicioRequest> { new(1, 4, 10) }));

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            service.RegistrarCheckInAsync(new CheckInRequest(2, treino.Id, null)));
    }

    [Fact]
    public async Task RegistrarCheckIn_Valido_SalvaHistorico()
    {
        using var db = NovoContexto();
        var service = new TreinoService(db);

        var checkIn = await service.RegistrarCheckInAsync(new CheckInRequest(1, null, "Treino concluído"));

        Assert.Equal(1, checkIn.AlunoId);
        Assert.Single(db.CheckIns);
    }
}
