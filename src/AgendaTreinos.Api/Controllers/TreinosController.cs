using AgendaTreinos.Api.Data;
using AgendaTreinos.Api.Dtos;
using AgendaTreinos.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaTreinos.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/treinos")]
public class TreinosController : ControllerBase
{
    private readonly AgendaTreinosDbContext _db;
    private readonly TreinoService _service;

    public TreinosController(AgendaTreinosDbContext db, TreinoService service)
    {
        _db = db;
        _service = service;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TreinoResponse>> Obter(int id, CancellationToken ct)
    {
        var treino = await _db.Treinos.Include(t => t.Exercicios).ThenInclude(te => te.Exercicio)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (treino is null) return NotFound(new ErroResponse("Treino não encontrado."));
        return Ok(ParaResponse(treino.Id, treino.AlunoId, treino.Nome, treino.CriadoEm,
            treino.Exercicios.OrderBy(te => te.Ordem)
                .Select(te => new TreinoExercicioResponse(te.ExercicioId, te.Exercicio!.Nome,
                    te.Exercicio.GrupoMuscular, te.Series, te.Repeticoes, te.Ordem)).ToList()));
    }

    [HttpPost]
    public async Task<ActionResult<TreinoResponse>> Criar(TreinoRequest request, CancellationToken ct)
    {
        try
        {
            var treino = await _service.CriarTreinoAsync(request, ct);
            var resultado = await Obter(treino.Id, ct);
            return CreatedAtAction(nameof(Obter), new { id = treino.Id }, resultado.Value);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new ErroResponse(ex.Message));
        }
    }

    [HttpPut("{treinoId:int}/exercicios/{exercicioId:int}/trocar")]
    public async Task<IActionResult> TrocarExercicio(int treinoId, int exercicioId, TrocaExercicioRequest request, CancellationToken ct)
    {
        try
        {
            await _service.TrocarExercicioAsync(treinoId, exercicioId, request.NovoExercicioId, ct);
            return NoContent();
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new ErroResponse(ex.Message));
        }
    }

    [HttpPost("/api/checkins")]
    public async Task<ActionResult<CheckInResponse>> RegistrarCheckIn(CheckInRequest request, CancellationToken ct)
    {
        try
        {
            var checkIn = await _service.RegistrarCheckInAsync(request, ct);
            return Created($"/api/alunos/{checkIn.AlunoId}/historico",
                new CheckInResponse(checkIn.Id, checkIn.AlunoId, checkIn.TreinoId, checkIn.RealizadoEm, checkIn.Observacao));
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new ErroResponse(ex.Message));
        }
    }

    private static TreinoResponse ParaResponse(int id, int alunoId, string nome, DateTime criadoEm,
        List<TreinoExercicioResponse> exercicios) => new(id, alunoId, nome, criadoEm, exercicios);
}
