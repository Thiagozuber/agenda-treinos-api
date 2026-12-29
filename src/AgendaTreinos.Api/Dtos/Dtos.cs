using System.ComponentModel.DataAnnotations;

namespace AgendaTreinos.Api.Dtos;

public record AlunoRequest(
    [Required, StringLength(120, MinimumLength = 2)] string Nome,
    [Required, EmailAddress] string Email);

public record AlunoResponse(int Id, string Nome, string Email, DateTime CriadoEm);

public record ExercicioRequest(
    [Required, StringLength(120, MinimumLength = 2)] string Nome,
    [Required, StringLength(60)] string GrupoMuscular,
    [StringLength(60)] string? Equipamento);

public record ExercicioResponse(int Id, string Nome, string GrupoMuscular, string? Equipamento);

public record TreinoExercicioRequest(
    [Range(1, int.MaxValue)] int ExercicioId,
    [Range(1, 20)] int Series,
    [Range(1, 100)] int Repeticoes);

public record TreinoRequest(
    [Range(1, int.MaxValue)] int AlunoId,
    [Required, StringLength(120, MinimumLength = 2)] string Nome,
    [Required, MinLength(1)] List<TreinoExercicioRequest> Exercicios);

public record TreinoExercicioResponse(int ExercicioId, string Nome, string GrupoMuscular, int Series, int Repeticoes, int Ordem);

public record TreinoResponse(int Id, int AlunoId, string Nome, DateTime CriadoEm, List<TreinoExercicioResponse> Exercicios);

public record TrocaExercicioRequest([Range(1, int.MaxValue)] int NovoExercicioId);

public record CheckInRequest(
    [Range(1, int.MaxValue)] int AlunoId,
    int? TreinoId,
    [StringLength(300)] string? Observacao);

public record CheckInResponse(int Id, int AlunoId, int? TreinoId, DateTime RealizadoEm, string? Observacao);

public record LoginRequest([Required] string Usuario, [Required] string Senha);

public record LoginResponse(string Token, DateTime ExpiraEm);

public record ErroResponse(string Erro, string? Detalhe = null);
