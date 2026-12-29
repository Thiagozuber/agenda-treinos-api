using AgendaTreinos.Api.Data;
using AgendaTreinos.Api.Domain;
using AgendaTreinos.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AgendaTreinos.Api.Services;

public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}

public class TreinoService
{
    private readonly AgendaTreinosDbContext _db;

    public TreinoService(AgendaTreinosDbContext db) => _db = db;

    public async Task<Treino> CriarTreinoAsync(TreinoRequest request, CancellationToken ct = default)
    {
        if (!await _db.Alunos.AnyAsync(a => a.Id == request.AlunoId, ct))
            throw new RegraNegocioException("Aluno não encontrado.");

        var ids = request.Exercicios.Select(e => e.ExercicioId).Distinct().ToList();
        var existentes = await _db.Exercicios.CountAsync(e => ids.Contains(e.Id), ct);
        if (existentes != ids.Count)
            throw new RegraNegocioException("Um ou mais exercícios não existem.");

        var treino = new Treino
        {
            AlunoId = request.AlunoId,
            Nome = request.Nome.Trim(),
            Exercicios = request.Exercicios.Select((e, i) => new TreinoExercicio
            {
                ExercicioId = e.ExercicioId,
                Series = e.Series,
                Repeticoes = e.Repeticoes,
                Ordem = i + 1
            }).ToList()
        };

        _db.Treinos.Add(treino);
        await _db.SaveChangesAsync(ct);
        return treino;
    }

    public async Task<TreinoExercicio> TrocarExercicioAsync(int treinoId, int exercicioAtualId, int novoExercicioId, CancellationToken ct = default)
    {
        var item = await _db.TreinoExercicios
            .Include(te => te.Exercicio)
            .FirstOrDefaultAsync(te => te.TreinoId == treinoId && te.ExercicioId == exercicioAtualId, ct)
            ?? throw new RegraNegocioException("Exercício não encontrado neste treino.");

        var novo = await _db.Exercicios.FindAsync(new object[] { novoExercicioId }, ct)
            ?? throw new RegraNegocioException("Novo exercício não encontrado.");

        if (!string.Equals(item.Exercicio!.GrupoMuscular, novo.GrupoMuscular, StringComparison.OrdinalIgnoreCase))
            throw new RegraNegocioException("O exercício equivalente precisa ser do mesmo grupo muscular.");

        if (await _db.TreinoExercicios.AnyAsync(te => te.TreinoId == treinoId && te.ExercicioId == novoExercicioId, ct))
            throw new RegraNegocioException("Este exercício já está no treino.");

        item.ExercicioId = novoExercicioId;
        await _db.SaveChangesAsync(ct);
        return item;
    }

    public async Task<CheckIn> RegistrarCheckInAsync(CheckInRequest request, CancellationToken ct = default)
    {
        if (!await _db.Alunos.AnyAsync(a => a.Id == request.AlunoId, ct))
            throw new RegraNegocioException("Aluno não encontrado.");

        if (request.TreinoId.HasValue &&
            !await _db.Treinos.AnyAsync(t => t.Id == request.TreinoId && t.AlunoId == request.AlunoId, ct))
            throw new RegraNegocioException("Treino não encontrado para este aluno.");

        var checkIn = new CheckIn
        {
            AlunoId = request.AlunoId,
            TreinoId = request.TreinoId,
            Observacao = request.Observacao
        };

        _db.CheckIns.Add(checkIn);
        await _db.SaveChangesAsync(ct);
        return checkIn;
    }
}
