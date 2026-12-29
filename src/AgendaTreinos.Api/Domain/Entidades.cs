namespace AgendaTreinos.Api.Domain;

public class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public List<Treino> Treinos { get; set; } = new();
    public List<CheckIn> CheckIns { get; set; } = new();
}

public class Exercicio
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string GrupoMuscular { get; set; } = string.Empty;
    public string? Equipamento { get; set; }
}

public class Treino
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public List<TreinoExercicio> Exercicios { get; set; } = new();
}

public class TreinoExercicio
{
    public int Id { get; set; }
    public int TreinoId { get; set; }
    public Treino? Treino { get; set; }
    public int ExercicioId { get; set; }
    public Exercicio? Exercicio { get; set; }
    public int Series { get; set; }
    public int Repeticoes { get; set; }
    public int Ordem { get; set; }
}

public class CheckIn
{
    public int Id { get; set; }
    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }
    public int? TreinoId { get; set; }
    public Treino? Treino { get; set; }
    public DateTime RealizadoEm { get; set; } = DateTime.UtcNow;
    public string? Observacao { get; set; }
}
