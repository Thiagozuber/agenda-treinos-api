using AgendaTreinos.Api.Data;
using AgendaTreinos.Api.Domain;
using AgendaTreinos.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaTreinos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/exercicios")]
public class ExerciciosController : ControllerBase
{
    private readonly AgendaTreinosDbContext _db;
    public ExerciciosController(AgendaTreinosDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExercicioResponse>>> Listar([FromQuery] string? grupoMuscular, CancellationToken ct)
    {
        var query = _db.Exercicios.AsQueryable();
        if (!string.IsNullOrWhiteSpace(grupoMuscular))
            query = query.Where(e => e.GrupoMuscular == grupoMuscular);
        return Ok(await query.OrderBy(e => e.GrupoMuscular).ThenBy(e => e.Nome)
            .Select(e => new ExercicioResponse(e.Id, e.Nome, e.GrupoMuscular, e.Equipamento)).ToListAsync(ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExercicioResponse>> Obter(int id, CancellationToken ct)
    {
        var exercicio = await _db.Exercicios.FindAsync(new object[] { id }, ct);
        return exercicio is null ? NotFound(new ErroResponse("Exercício não encontrado."))
            : Ok(new ExercicioResponse(exercicio.Id, exercicio.Nome, exercicio.GrupoMuscular, exercicio.Equipamento));
    }

    [HttpPost]
    public async Task<ActionResult<ExercicioResponse>> Criar(ExercicioRequest request, CancellationToken ct)
    {
        var exercicio = new Exercicio
        {
            Nome = request.Nome.Trim(),
            GrupoMuscular = request.GrupoMuscular.Trim(),
            Equipamento = request.Equipamento?.Trim()
        };
        _db.Exercicios.Add(exercicio);
        await _db.SaveChangesAsync(ct);
        var response = new ExercicioResponse(exercicio.Id, exercicio.Nome, exercicio.GrupoMuscular, exercicio.Equipamento);
        return CreatedAtAction(nameof(Obter), new { id = exercicio.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExercicioResponse>> Atualizar(int id, ExercicioRequest request, CancellationToken ct)
    {
        var exercicio = await _db.Exercicios.FindAsync(new object[] { id }, ct);
        if (exercicio is null) return NotFound(new ErroResponse("Exercício não encontrado."));
        exercicio.Nome = request.Nome.Trim();
        exercicio.GrupoMuscular = request.GrupoMuscular.Trim();
        exercicio.Equipamento = request.Equipamento?.Trim();
        await _db.SaveChangesAsync(ct);
        return Ok(new ExercicioResponse(exercicio.Id, exercicio.Nome, exercicio.GrupoMuscular, exercicio.Equipamento));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
    {
        var exercicio = await _db.Exercicios.FindAsync(new object[] { id }, ct);
        if (exercicio is null) return NotFound(new ErroResponse("Exercício não encontrado."));
        _db.Exercicios.Remove(exercicio);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
